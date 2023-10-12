using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace YarpPrototype.Tests
{
    public class MLModelTests
    {
        // alle typer malicious input + sekvensdiagram !!

        [Fact]
        public void MLModel_MaliciousInput_ReturnsAnorm()
        {
            var maliciousInput = "<script>";
            var sampleData = new MLModel.ModelInput() {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };
            var result = MLModel.Predict(sampleData);

            Assert.Equal("anom", result.PredictedLabel);
        }

        [Fact]
        public void MLModel_NormalInput_ReturnsNorm()
        {
            var maliciousInput = "text";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };
            var result = MLModel.Predict(sampleData);

            Assert.Equal("norm", result.PredictedLabel);
        }
    }
}
