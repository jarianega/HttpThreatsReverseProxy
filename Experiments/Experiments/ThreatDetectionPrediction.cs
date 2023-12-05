using Microsoft.ML.Data;
using System.Transactions;

namespace YarpPrototype.ML.Experiments
{
    public class ThreatDetectionPrediction
    {
        [ColumnName("Label")]
        public bool Prediction { get; set; }
    }
}
