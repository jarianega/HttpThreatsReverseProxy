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
        [Fact]
        public void MLModel_PathTraversalInput_ReturnsAnorm()
        {
            var maliciousInput = "/../{file}";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };
            var result = MLModel.Predict(sampleData);

            Assert.Equal("anom", result.PredictedLabel);
        }

        [Fact]
        public void MLModel_CmdiInput_ReturnsAnorm()
        {
            var maliciousInput = "c:/";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };
            var result = MLModel.Predict(sampleData);

            Assert.Equal("anom", result.PredictedLabel);
        }
        [Fact]
        public void MLModel_SQLiInput_ReturnsAnorm()
        {
            var maliciousInput = "' or 1=1";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };
            var result = MLModel.Predict(sampleData);

            Assert.Equal("anom", result.PredictedLabel);
        }

        [Fact]
        public void MLModel_XXSInput_ReturnsAnorm()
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
