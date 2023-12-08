using Microsoft.ML;
using YarpPrototype.ML.Experiments;

var context = new MLContext();

//var experiment = new ApiExperiment(context);
//var pipeline = experiment.SetUpData(); // 31067 rækker

//// ML.NET trainers til binær klassifikation
//var sdcaModel = experiment.TrainModelSdca(pipeline);
//experiment.EvaluateModel(sdcaModel, "SDCA");

//var fastForestModel = experiment.TrainModelFastForest(pipeline);
//experiment.EvaluateModel(fastForestModel, "Fast forest");

//var linearSvmModel = experiment.TrainModelLinearSvm(pipeline);
//experiment.EvaluateModel(linearSvmModel, "SVM");

//var cvLinearSvmModel = experiment.TrainModelLinearSvmCrossValidation(pipeline);
//experiment.EvaluateModel(cvLinearSvmModel, "SVM w/ cross validation");

//experiment.SaveModel(sdcaModel);
//experiment.LoadAndUseModel();

//// Integration med TensorFlow til neural netværk
////Console.WriteLine();
////var data = TensorFlowExperiment.SetUpData();
////TensorFlowExperiment.TrainAndEvaluateModel(data);

//// Eksperiment med forskellige datamænder - alle med Average Perceptron Trainer
//var dataExperiment = new DataExperiment(context);
//dataExperiment.EvaluateRows(100);
//dataExperiment.EvaluateRows(1000);
//dataExperiment.EvaluateRows(10000);
//dataExperiment.EvaluateRows(20000);
//dataExperiment.EvaluateRows(31067);

// AutoML eksperiment
var autoMlExperiment = new AutoMlExperiment(context);
var results = await autoMlExperiment.TrainModelsAsync();
autoMlExperiment.EvaluateModels(results);