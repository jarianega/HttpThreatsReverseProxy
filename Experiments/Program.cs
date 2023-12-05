using Microsoft.ML;
using YarpPrototype.ML.Experiments;

var context = new MLContext();

var experiment = new ApiExperiment(context);
var pipeline = experiment.SetUpData(); // 31067 rækker

// ML.NET trainers til binær klassifikation
var averagedPerceptronModel = experiment.TrainModelAveragedPerceptron(pipeline);
experiment.EvaluateModel(averagedPerceptronModel, "Averaged perceptron");

var cvAveragedPerceptronModel = experiment.TrainModelAveragedPerceptronWithCrossValidation(pipeline);
experiment.EvaluateModel(cvAveragedPerceptronModel, "Averaged perceptron w/ cross validation");

// flere

// Integration med TensorFlow til neural netværk
TensorFlowExperiment.TrainModel();
TensorFlowExperiment.EvaluateModel();

// AutoML eksperiment
var autoMlExperiment = new AutoMlExperiment(context);
var results = await autoMlExperiment.TrainModelsAsync();
autoMlExperiment.EvaluateModel(results);

experiment.SaveModel(averagedPerceptronModel);
experiment.LoadAndUseModel();

// Eksperiment med forskellige datamænder - alle med Average Perceptron Trainer
var dataExperiment = new DataExperiment(context);
dataExperiment.EvaluateRows(1000);
dataExperiment.EvaluateRows(10000);
dataExperiment.EvaluateRows(20000);
dataExperiment.EvaluateRows(31067);