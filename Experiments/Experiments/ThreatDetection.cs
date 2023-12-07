using Microsoft.ML.Data;

namespace YarpPrototype.ML.Experiments;

public class ThreatDetectionData
{
    [LoadColumn(0)]
    public string Payload { get; set; }

    [LoadColumn(1)]
    public string Length { get; set; }

    [LoadColumn(3)]
    [ColumnName("Label")]
    public string Label { get; set; }
}

public class ThreatDetectionPrediction
{
    [ColumnName("Label")]
    public bool Prediction { get; set; }
}