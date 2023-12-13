using Experiments.Experiments;
using Microsoft.ML;
using Microsoft.ML.AutoML;

namespace YarpPrototype.ML.Experiments
{
    public class AutoMlExperiment
    {
        private readonly MLContext _context;
        private IDataView _trainValidationData;

        public AutoMlExperiment(MLContext context)
        {
            _context = context;
        }

        public async Task<List<TrialResult>> TrainModelsAsync()
        {
            Console.WriteLine();
            Console.WriteLine("AutoML");

            var dataPath = Path.GetFullPath(@"payload_full.csv");
            _trainValidationData = _context.Data.LoadFromTextFile<ThreatDetectionData>("payload_full.csv", separatorChar: ',', hasHeader: true, allowQuoting: true);

            // AutoML kan selv inferere features
            ColumnInferenceResults columnInference = _context.Auto().InferColumns(dataPath, labelColumnName: "label", separatorChar: ',', allowQuoting: true);

            // bruger en SweepablePipeline til binær klassifikation, multiklassifikation og regression tasks

            //SweepablePipeline pipeline = _context
            //    .Auto().Featurizer(_trainValidationData, columnInformation: columnInference.ColumnInformation)
            //    .Append(_context.Transforms.Conversion.MapValue(
            //        "Label",
            //        new Dictionary<string, bool> { { "norm", true }, { "anom", false } }
            //        ))
            //    .Append(_context
            //        .Auto()
            //        .BinaryClassification(labelColumnName: "Label"));

            SweepablePipeline pipeline = _context
                .Transforms.Text.FeaturizeText("Payload", "Payload")
                .Append(_context.Transforms.Text.FeaturizeText("Length", "Length"))
                .Append(_context.Transforms.Conversion.MapValue(
                    "Label",
                    new Dictionary<string, bool> { { "norm", true }, { "anom", false } }
                    ))
                .Append(_context.Transforms.Concatenate("Features", "Payload", "Length"))
                .Append(_context
                    .Auto()
                    .BinaryClassification(labelColumnName: "Label")); // AutoML har SearchSpace og SweepableEstimator til binær klassifikation

            AutoMLExperiment experiment = _context.Auto().CreateExperiment();
            experiment.SetPipeline(pipeline).SetBinaryClassificationMetric(BinaryClassificationMetric.Accuracy, labelColumn: "Label").SetTrainingTimeInSeconds(60).SetDataset(_trainValidationData);

            // monitor-klasse som nedarver IMonitor gør det muligt at gemme resultater undervejs, som modellen træner og før den bedste model afgøres og returneres af AutoML
            var monitor = new AutoMlExperimentMonitor(pipeline);
            experiment.SetMonitor(monitor);

            // checkpoints kan bruges til at gemme, hvis der skulle gå noget galt undervejs
            //var checkpointPath = Path.Join(Directory.GetCurrentDirectory(), "automl");
            //experiment.SetCheckpoint(checkpointPath);

            var cancellationToken = new CancellationTokenSource().Token;
            await experiment.RunAsync(cancellationToken);

            return monitor.GetCompletedTrials();
        }

        public void EvaluateModels(List<TrialResult> trialResults)
        {
            for (int i = 0; i < trialResults.Count; i++)
            {
                if (trialResults[i] != null)
                {
                    Console.WriteLine($"Metrics Trial {i}: {trialResults[i].Metric}, loss: {trialResults[i].Loss}");

                    // fortolk modellens forudsigelser vha. Permutation Feature Importance (PFI), PFI giver den relative vigtighed hver feature har for forudsigelsen (tager meget lang tid!)

                    //var model = trialResults[i].Model;

                    //var lastTransformer = ((TransformerChain<ITransformer>)model).LastTransformer;
                    //var linearPredictor = (ISingleFeaturePredictionTransformer<object>)lastTransformer;

                    //var transformedData = model.Transform(_trainValidationData);

                    //var pfiResults = _context
                    //    .BinaryClassification
                    //    .PermutationFeatureImportance(
                    //        linearPredictor,
                    //        transformedData,
                    //        permutationCount: 3);

                    //var featureImportance = pfiResults
                    //    .Select(x => x.Accuracy)
                    //    .OrderByDescending(x => x);

                    //Console.WriteLine("Feature\tPFI");

                    //foreach (var feature in featureImportance)
                    //{
                    //    Console.WriteLine($"{feature}");
                    //}
                }
            }
        }

        public record TrialResultsFromAutoMlExperiment(
            List<TrialResult> trialResults,
            TrialResult bestModel);
    }
}
