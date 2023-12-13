using Xunit;

namespace YarpPrototype.Tests
{
    [Collection("MlModelCollection")]
    public class MLModelTests
    {
        [Fact]
        public void MLModel_PathTraversalInput_ReturnsAnorm()
        {
            // Arrange
            var maliciousInput = "/../{file}";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };

            // Act
            var result = MLModel.Predict(sampleData);

            // Assert
            Assert.Equal("anom", result.PredictedLabel);
        }

        [Fact]
        public void MLModel_CommandInjectionInput_ReturnsAnorm()
        {
            // Arrange 
            var maliciousInput = "c:/";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };

            // Act
            var result = MLModel.Predict(sampleData);

            // Assert
            Assert.Equal("anom", result.PredictedLabel);
        }
        [Fact]
        public void MLModel_SQLiInput_ReturnsAnorm()
        {
            // Arrange
            var maliciousInput = "' or 1=1";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };

            // Act
            var result = MLModel.Predict(sampleData);

            // Assert
            Assert.Equal("anom", result.PredictedLabel);
        }

        [Fact]
        public void MLModel_XSSInput_ReturnsAnorm()
        {
            // Arrange
            var maliciousInput = "<script>";
            var sampleData = new MLModel.ModelInput() {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };

            // Act
            var result = MLModel.Predict(sampleData);

            // Assert
            Assert.Equal("anom", result.PredictedLabel);
        }

        [Fact]
        public void MLModel_EdgyInput_ReturnsNorm()
        {
            // Arrange
            var maliciousInput = "manuscript";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };

            // Act
            var result = MLModel.Predict(sampleData);

            // Assert
            Assert.Equal("norm", result.PredictedLabel);
        }

        [Fact]
        public void MLModel_NormalInput_ReturnsNorm()
        {
            // Arrange
            var maliciousInput = "text";
            var sampleData = new MLModel.ModelInput()
            {
                Payload = maliciousInput,
                Length = maliciousInput.Length.ToString()
            };

            // Act
            var result = MLModel.Predict(sampleData);

            // Assert
            Assert.Equal("norm", result.PredictedLabel);
        }
    }
}
