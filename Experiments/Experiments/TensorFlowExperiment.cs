using static Tensorflow.Binding;
using Tensorflow;
using static PandasNet.PandasApi;

namespace YarpPrototype.ML.Experiments;

public class TensorFlowExperiment
{
    public static IDatasetV2[] SetUpData()
    {
        var dataPath = Path.GetFullPath(@"payload_full.csv");
        var dataFrame = pd.read_csv(dataPath, names: new[] { "payload", "length", "attack_type", "label" }, header: 0);
        Console.WriteLine();
        Console.WriteLine(dataFrame.head());

        var featureNames = new[] { "payload", "length" };
        var features = dataFrame[featureNames];
        var labelName = new[] { "label" };
        var label = dataFrame[labelName];

        Console.WriteLine();
        Console.WriteLine(features.head());
        Console.WriteLine(label.head());

        //features -> vector
        //feature vector -> float/lign.
        //label -> float/lign.

        var dataSet = tf.data.Dataset.from_tensor_slices(features, label);
        var dataSetShuffled = dataSet.shuffle(0);

        var dataSetSize = dataSetShuffled.Count();
        var trainSize = (int)0.7 * dataSetSize;
        var validationSize = (int)0.15 * dataSetSize;
        var testSize = (int)0.15 * dataSetSize;

        var trainDataSet = dataSetShuffled.take(trainSize);
        var testDataSet = dataSetShuffled.skip(trainSize).take(testSize);
        var validationDataSet = dataSetShuffled.skip(validationSize);

        return new[] { trainDataSet, testDataSet, validationDataSet };
    }

    public static void TrainAndEvaluateModel(IDatasetV2[] trainSets)
    {
        var inputs = tf.keras.Input(shape: 784);

        var dense = tf.keras.layers.Dense(64, activation: tf.keras.activations.Relu);
        var outputs = dense.Apply(inputs);

        outputs = tf.keras.layers.Dense(10).Apply(outputs);

        var model = tf.keras.Model(inputs, outputs, name: "mnist_model");

        model.summary();

        model.compile(
            optimizer: tf.keras.optimizers.Adam(learning_rate: (float)0.001), // Adam bruges typisk
            loss: tf.keras.losses.BinaryCrossentropy(),
            metrics: new[] { "accuracy" });

        model.fit(trainSets[0], batch_size: 64, epochs: 20, validation_data: trainSets[2]); // batch-size er antal samples som bruges hver iteration, epochs er iterationer modellen træner

        //model.evaluate(trainSets[1]);
    }
}
