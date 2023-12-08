using Xunit;

namespace YarpPrototype.Tests
{
    [Collection("MlModelCollection")]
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
        public void MLModel_CommandInjectionInput_ReturnsAnorm()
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
        public void MLModel_EdgyInput_ReturnsNorm()
        {
            var maliciousInput = "manuscript";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };
            var result = MLModel.Predict(sampleData);

            Assert.Equal("norm", result.PredictedLabel);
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
