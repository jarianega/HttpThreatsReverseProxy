using Microsoft.Data.Analysis;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using System.Collections.Immutable;
using static Microsoft.ML.DataOperationsCatalog;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace YarpPrototype.ML.Experiments;

public class ApiExperiment
{
    private MLContext _context;
    private IDataView _trainingData; // burde det være dataFrame?
    private IDataView _trainSet;
    private IDataView _testSet;

    public ApiExperiment(MLContext context)
    {
        // kan initialiseres med seed, hvis denne sættes, vil MLContext miljøet blive deterministisk, når den ikke er sat, er det ikke-deterministisk og ændrer sig for hver gang programmet køres
        _context = context;
    }

    public IEstimator<ITransformer> SetUpData()
    {
        // kan indeholde tal, tekst, booleans, vectors mv., data kan loades fra filer eller streams, in-memory collections, JSON / XML, databaser mv., hasHeader ignorerer allerførste linje (hvor der typisk står, hvad de enkelte kolonner indeholder)
        _trainingData = _context.Data.LoadFromTextFile<ThreatDetectionData>("payload_full.csv", separatorChar: ',', hasHeader: true, allowQuoting: true);

        // DataFrames er todimensionelle datastrukturer - det er vel sådan en fil, jeg har ? :
        var dataPath = Path.GetFullPath(@"payload_full.csv");
        var dataFrame = DataFrame.LoadCsv(dataPath);
        Console.WriteLine(dataFrame.Info()); // kolonne datatyper
        Console.WriteLine(dataFrame.Description()); // resume af dataen
        // m.fl.

        var dataTransformPipeline = CreatePipelineAndTransformData();

        // vis data
        var preview = _trainingData.Preview();
        Console.WriteLine(preview.Schema);

        // split data til træning og testning
        TrainTestData dataSplit = _context.Data.TrainTestSplit(_trainingData, testFraction: 0.2);
        _trainSet = dataSplit.TrainSet;
        _testSet = dataSplit.TestSet;

        var previewTest = _testSet.Preview();

        foreach (var column in previewTest.Schema)
        {
            Console.WriteLine($"Column Name: {column.Name}");
            Console.WriteLine($"Column Type: {column.Type}");
            // Add more properties if available in your schema representation
            Console.WriteLine();
        }

        foreach (var row in previewTest.RowView)
        {
            Console.WriteLine();
            Console.WriteLine("New row");

            foreach (var value in row.Values)
            {
                Console.WriteLine($"Column key: {value.Key}");
                Console.WriteLine($"Column value: {value.Value}");
            }
        }

        return dataTransformPipeline;
    }

    private IEstimator<ITransformer> CreatePipelineAndTransformData()
    {
        // transformere tager imod dataen og returnerer ny, transformeret data, indbyggede data transforms til at erstatte manglende værdier, konvertere data, featurize tekst mv.
        // med FeaturizeText omdannes teksten til talværdier, og med DropColumns ignoreres den valgte kolonne, med Concatenate samles features til en feature vector (kaldet Features)
        IEstimator<ITransformer> dataTransformPipeline = _context
            .Transforms.Text.FeaturizeText("Payload", "Payload")
            .Append(_context.Transforms.Text.FeaturizeText("Length", "Length"))
            .Append(_context.Transforms.Conversion.MapValue(
                "Label",
                new Dictionary<string, bool> { { "norm", true }, { "anom", false } }
                ))
            //.Append(context.Transforms.DropColumns("attack_type"))
            .Append(_context.Transforms.Concatenate("Features", "Payload", "Length"));
        return dataTransformPipeline;
    }

    public ITransformer TrainModelAveragedPerceptron(IEstimator<ITransformer> dataTransformPipeline)
    {
        // man skal vælge en TASK, ml.net tilbyder over 30 algortimer/TRAINERS til forskellige TASKS *
        var trainer = _context.BinaryClassification.Trainers.AveragedPerceptron();
        IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

        // en estimator tager imod data, lærer fra den og skaber en transformer. Træningsdataen er input og den trænede model er output - dvs. den trænede model er en transformer, som laver features fra ny data om til output forudsigelser
        var model = trainingPipeline.Fit(_trainSet);

        return model;
    }

    public ITransformer TrainModelAveragedPerceptronWithCrossValidation(IEstimator<ITransformer> dataTransformPipeline)
    {
        var trainer = _context.BinaryClassification.Trainers.AveragedPerceptron();
        IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

        // (5-fold) CROSS VALIDATION: opdeler dataen i 5 lige store dele, træner en model på hver af dem, evaluerer hver model, returnerer hver model og dens metrics
        var cvResults = _context.BinaryClassification.CrossValidateNonCalibrated(_trainSet, trainingPipeline, numberOfFolds: 5);
        IEnumerable<double> accuracy = cvResults.Select(fold => fold.Metrics.Accuracy);
        // Select all models
        ITransformer[] models = cvResults
            .OrderByDescending(fold => fold.Metrics.Accuracy)
            .Select(fold => fold.Model)
            .ToArray();
        // Get Top Model
        ITransformer topModel = models[0];
        return topModel;
    }

    //public ITransformer TrainModel(IEstimator<ITransformer> dataTransformPipeline)
    //{
    //    var trainer = _context.BinaryClassification.Trainers();
    //    IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

    //    return trainingPipeline.Fit(_trainSet);
    //}

    // flere trainers
    // * følgende kan bruges til binær klassifikation: k-nearest neighbours, naive bayes, logistic regression, support vector machines, neural netværk, decision trees, (random forests)
    // følgende kan udvides til multi-label/-output: k-nearest neighbours, decision trees, neural netværk
    // ml trainers til binær klassifikation: AveragedPerceptronTrainer, SdcaLogisticRegressionBinaryTrainer, SdcaNonCalibratedBinaryTrainer, SymbolicSgdLogisticRegressionBinaryTrainer, LbfgsLogisticRegressionBinaryTrainer, LightGbmBinaryTrainer, FastTreeBinaryTrainer, FastForestBinaryTrainer, GamBinaryTrainer, FieldAwareFactorizationMachineTrainer, PriorTrainer, LinearSvmTrainer (læs dem alle og vælg 5-ish)

    public void EvaluateModel(ITransformer model, string modelType)
    {
        IDataView predictions = model.Transform(_testSet);

        var metrics = _context.BinaryClassification.EvaluateNonCalibrated(predictions, labelColumnName: "Label");
        Console.WriteLine();
        Console.WriteLine(modelType + " metrics:");
        Console.WriteLine("Accuracy: " + metrics.Accuracy);
        Console.WriteLine("AUC: " + metrics.AreaUnderPrecisionRecallCurve);
        Console.WriteLine("F1-score: " + metrics.F1Score);

        // fortolk modellens forudsigelser vha. Permutation Feature Importance (PFI), PFI giver den relative vigtighed hver feature har for forudsigelsen - kan ikke bruges med pipeline ?
        //var permutationFeatureImportance = context
        //    .BinaryClassification
        //    .PermutationFeatureImportance(model, predictions, permutationCount: 3);

        //// Order features by importance
        //var featureImportanceMetrics =
        //    permutationFeatureImportance
        //        .Select((metric, index) => new { index, metric.Accuracy })
        //        .OrderByDescending(myFeatures => Math.Abs(myFeatures.RSquared.Mean));

        //Console.WriteLine("Feature\tPFI");

        //foreach (var feature in featureImportanceMetrics)
        //{
        //    Console.WriteLine($"{featureColumnNames[feature.index],-20}|\t{feature.RSquared.Mean:F6}");
        //}
    }

    public void SaveModel(ITransformer model)
    {
        // gem model som binær fil, som derefter kan integreres i .NET applicationer
        _context.Model.Save(model, _trainingData.Schema, "model.zip");
    }

    public void LoadAndUseModel()
    {
        // når modellen er gemt, kan den loades i .NET applicationer
        MLContext mlContext = new MLContext();
        DataViewSchema predictionPipelineSchema;
        ITransformer trainedModel = mlContext.Model.Load("model.zip", out predictionPipelineSchema);

        // You can then use the loaded model to start making predictions. You can use the Prediction Engine, which is a convenience API used for making single predictions, or the Transform method, which is used for making batch predictions.
        var predEngine = mlContext.Model.CreatePredictionEngine<ThreatDetectionData, ThreatDetectionPrediction>(trainedModel);
        ThreatDetectionData sampleComment = new ThreatDetectionData
        {
            Payload = "something",
            Length = "30"
        };
        ThreatDetectionPrediction result = predEngine.Predict(sampleComment);
        Console.WriteLine(result.Prediction);
        // ved én forudsigelse bruges PreditionEngine, men denne er ikke thread-safe, så ved flere ønskede forudsigelser bruges PredictEnginePool, som laver en ObjectPool af PredictionEngine objekter, PredictEnginePoolen addes til builder.Services dvs. vha. dependency injection (alternativt kan man bruge Transform)
        // modellen kan re-traines ved i Fit()-metoden også at give modellens parametre med
    }
}
