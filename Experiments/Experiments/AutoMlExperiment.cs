using Microsoft.Data.Analysis;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using static TorchSharp.torch.utils;

namespace YarpPrototype.ML.Experiments
{
    public class AutoMlExperiment
    {
        private readonly MLContext _context;

        public AutoMlExperiment(MLContext context)
        {
            _context = context;
        }

        public async Task<List<TrialResult>> TrainModelsAsync()
        {
            var trialResults = new List<TrialResult>();

            var dataPath = Path.GetFullPath(@"payload_full.csv");
            var trainValidationData = _context.Data.LoadFromTextFile<ThreatDetectionData>("payload_full.csv", separatorChar: ',', hasHeader: true, allowQuoting: true);

            // AutoML kan selv inferere disse:
            ColumnInferenceResults columnInference = _context.Auto().InferColumns(dataPath, labelColumnName: "label", separatorChar: ',', allowQuoting: true);

            // bruger en SweepablePipeline til binær klassifikation, multiklassifikation og regression tasks
            SweepablePipeline pipeline = _context
                .Auto()
                .Featurizer(trainValidationData, columnInformation: columnInference.ColumnInformation)
                .Append(_context
                    .Auto()
                    .BinaryClassification(labelColumnName: "Label"));

            AutoMLExperiment experiment = _context.Auto().CreateExperiment();

            experiment.SetPipeline(pipeline).SetBinaryClassificationMetric(BinaryClassificationMetric.Accuracy, labelColumn: "Label").SetTrainingTimeInSeconds(60).SetDataset(trainValidationData);

            TrialResult experimentResults = await experiment.RunAsync();

            return trialResults;
        }

        public void EvaluateModel(List<TrialResult> trialResults)
        {
            foreach (TrialResult trialResult in trialResults)
            {
                if (trialResult != null)
                {
                    Console.WriteLine(trialResult.Metric);
                }
            }

            // undersøge min rigtige model med IMonitor, sætte checkpoints
        }
    }
}
