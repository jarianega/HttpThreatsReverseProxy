using Microsoft.Data.Analysis;
using Microsoft.ML;
using static Microsoft.ML.DataOperationsCatalog;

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
                new Dictionary<string, bool> { { "norm", false }, { "anom", true } }
                ))
            //.Append(context.Transforms.DropColumns("attack_type"))
            .Append(_context.Transforms.Concatenate("Features", "Payload", "Length"));
        return dataTransformPipeline;
    }

    // man skal vælge en TASK, ml.net tilbyder over 30 algortimer/TRAINERS til forskellige TASKS
    // følgende kan bruges til binær klassifikation: k-nearest neighbours, naive bayes, logistic regression, support vector machines, neural netværk, decision trees, (random forests)
    // følgende kan udvides til multi-label/-output: k-nearest neighbours, decision trees, neural netværk
    // ml trainers til binær klassifikation: AveragedPerceptronTrainer, SdcaLogisticRegressionBinaryTrainer, SdcaNonCalibratedBinaryTrainer, SymbolicSgdLogisticRegressionBinaryTrainer, LbfgsLogisticRegressionBinaryTrainer, LightGbmBinaryTrainer, FastTreeBinaryTrainer, FastForestBinaryTrainer, GamBinaryTrainer, FieldAwareFactorizationMachineTrainer, PriorTrainer, LinearSvmTrainer

    // Stochastic Dual Coordinate Ascent (SDCA) metode, alt efter loss-metode SVM el. logistisk regression mv.
    public ITransformer TrainModelSdca(IEstimator<ITransformer> dataTransformPipeline)
    {
        var trainer = _context.BinaryClassification.Trainers.SdcaNonCalibrated();
        IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

        return trainingPipeline.Fit(_trainSet);
    }

    // Decision tree, random forest implementation
    public ITransformer TrainModelFastForest(IEstimator<ITransformer> dataTransformPipeline)
    {
        var trainer = _context.BinaryClassification.Trainers.FastForest();
        IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

        return trainingPipeline.Fit(_trainSet);
    }

    // SVM
    public ITransformer TrainModelLinearSvm(IEstimator<ITransformer> dataTransformPipeline)
    {
        var trainer = _context.BinaryClassification.Trainers.LinearSvm();
        IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

        return trainingPipeline.Fit(_trainSet);
    }

    // (5-fold) CROSS VALIDATION: opdeler dataen i 5 lige store dele, træner en model på hver af dem, evaluerer hver model, returnerer hver model og dens metrics, her 'oven på' SVM
    public ITransformer TrainModelLinearSvmCrossValidation(IEstimator<ITransformer> dataTransformPipeline)
    {
        var trainer = _context.BinaryClassification.Trainers.LinearSvm();
        IEstimator<ITransformer> trainingPipeline = dataTransformPipeline.Append(trainer);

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

    public void EvaluateModel(ITransformer model, string modelType)
    {
        IDataView predictions = model.Transform(_testSet);

        var metrics = _context.BinaryClassification.EvaluateNonCalibrated(predictions, labelColumnName: "Label");

        Console.WriteLine();
        Console.WriteLine(modelType + " metrics:");
        Console.WriteLine("Accuracy: " + metrics.Accuracy); // størrelsen af korrekte forudsigelser med test datasættet, ratio af antal korrekte forudsigelser ift. det totale antal input samples, jo tættere på 1 jo bedre, men rammer man præcis 1, betyder det, at der er et problem med modellen (eks. overfitting)
        Console.WriteLine("AUC: " + metrics.AreaUnderRocCurve); // 'area under the curve' måler området under kurven skabt ved at sweepe? de sande positiver vs. de falske positiver, jo tættere på 1 jo bedre og det bør være over mindst 0,5 for at være en acceptabel model
        Console.WriteLine("AUCPR: " + metrics.AreaUnderPrecisionRecallCurve); // 'area under the curve of a precistion-recall curve' måler success af forudsigelser, når klasserne er ubalanceret, jo tættere på 1 jo bedre, viser præcision og mængde af positive resultater (recall)
        Console.WriteLine("F1-score: " + metrics.F1Score); // også kaldet 'balanced F-score' eller 'F-measure', måler det harmoniske gennemsnit af præcision og recall, jo tættere på 1 jo bedre, allerbedst ved 1, fortæller hvor præcis classifieren er
        Console.WriteLine("Confusion matrix: " + metrics.ConfusionMatrix.GetFormattedConfusionTable());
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
        ThreatDetectionData sample = new ThreatDetectionData
        {
            Payload = "some text from HTTP request",
            Length = "27"
        };
        ThreatDetectionPrediction result = predEngine.Predict(sample);
        Console.WriteLine();
        Console.WriteLine($"Prediction (is malicious) from chosen model: {result.Prediction} with input sample: Payload = \"{sample.Payload}\" and Length = \"{sample.Length}\"");
        // ved én forudsigelse bruges PreditionEngine, men denne er ikke thread-safe, så ved flere ønskede forudsigelser bruges PredictEnginePool, som laver en ObjectPool af PredictionEngine objekter, PredictEnginePoolen addes til builder.Services dvs. vha. dependency injection (alternativt kan man bruge Transform)
        // modellen kan re-traines ved i Fit()-metoden også at give modellens parametre med
    }
}
