using Microsoft.Data.Analysis;
using Microsoft.ML;
using static Microsoft.ML.DataOperationsCatalog;

namespace YarpPrototype.ML.Experiments
{
    public class DataExperiment
    {
        private MLContext _context;

        public DataExperiment(MLContext context)
        {
            _context = context;
        }

        public void EvaluateRows(int count)
        {
            var trainingData = _context.Data.LoadFromTextFile<ThreatDetectionData>("payload_full.csv", separatorChar: ',', hasHeader: true, allowQuoting: true);
            var shuffledData = _context.Data.ShuffleRows(trainingData);

            var dataTransformPipeline = CreatePipelineAndTransformData();

            TrainTestData dataSplit = _context.Data.TrainTestSplit(shuffledData, testFraction: 0.2);
            var trainSet = dataSplit.TrainSet;
            var testSet = dataSplit.TestSet;

            var data = _context.Data.TakeRows(trainSet, count);

            var trainer = _context.BinaryClassification.Trainers.AveragedPerceptron();
            IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

            var model = trainingPipeline.Fit(data);

            IDataView predictions = model.Transform(testSet);
            var metrics = _context.BinaryClassification.EvaluateNonCalibrated(predictions, labelColumnName: "Label");
            Console.WriteLine();
            Console.WriteLine(count + " rows:");
            Console.WriteLine("Accuracy: " + metrics.Accuracy);
            Console.WriteLine("AUC: " + metrics.AreaUnderPrecisionRecallCurve);
            Console.WriteLine("F1-score: " + metrics.F1Score);
        }

        private IEstimator<ITransformer> CreatePipelineAndTransformData()
        {
            IEstimator<ITransformer> dataTransformPipeline = _context
                .Transforms.Text.FeaturizeText("Payload", "Payload")
                .Append(_context.Transforms.Text.FeaturizeText("Length", "Length"))
                .Append(_context.Transforms.Conversion.MapValue(
                    "Label",
                    new Dictionary<string, bool> { { "norm", true }, { "anom", false } }
                    ))
                .Append(_context.Transforms.Concatenate("Features", "Payload", "Length"));
            return dataTransformPipeline;
        }
    }
}
