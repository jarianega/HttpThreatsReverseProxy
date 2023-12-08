using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Signature;
using System.Security.Cryptography;
using Xunit;
using YarpPrototype.Middleware;

namespace YarpPrototype.Tests
{
    public class SignatureTests
    {
        [Fact]
        public async void Signature_SameKey_BothCallsNext()
        {
            // Arrange
            var nextWasCalledCreate = false;
            RequestDelegate requestDelegateCreate = async (x) => { nextWasCalledCreate = true; };

            var nextWasCalledVerify = false;
            RequestDelegate requestDelegateVerify = async (x) => { nextWasCalledVerify = true; };

            var rsa = RSA.Create();

            var fakeConfigCreate = Substitute.For<IConfigurationRoot>();
            fakeConfigCreate["ProxySignaturePrivateKey"].Returns(rsa.ToXmlString(true));

            var fakeConfigVerify = Substitute.For<IConfigurationRoot>();
            fakeConfigVerify["ProxySignaturePublicKey"].Returns(rsa.ToXmlString(false));

            var createSignature = new CreateSignatureMiddleware(requestDelegateCreate, fakeConfigCreate);
            var verifySignature = new VerifySignatureMiddleware(requestDelegateVerify, fakeConfigVerify);

            var fakeHttpContext = new DefaultHttpContext();

            // Act
            await createSignature.InvokeAsync(fakeHttpContext);
            await verifySignature.InvokeAsync(fakeHttpContext);

            // Assert
            Assert.True(nextWasCalledCreate);
            Assert.True(nextWasCalledVerify);
        }

        [Fact]
        public async void Signature_DifferentKeys_VerifyDoesNotCallNext()
        {
            // Arrange
            var nextWasCalledCreate = false;
            RequestDelegate requestDelegateCreate = async (x) => { nextWasCalledCreate = true; };

            var nextWasCalledVerify = false;
            RequestDelegate requestDelegateVerify = async (x) => { nextWasCalledVerify = true; };

            var rsaCreate = RSA.Create();
            var rsaVerify = RSA.Create();

            var fakeConfigCreate = Substitute.For<IConfigurationRoot>();
            fakeConfigCreate["ProxySignaturePrivateKey"].Returns(rsaCreate.ToXmlString(true));

            var fakeConfigVerify = Substitute.For<IConfigurationRoot>();
            fakeConfigVerify["ProxySignaturePublicKey"].Returns(rsaVerify.ToXmlString(false));

            var createSignature = new CreateSignatureMiddleware(requestDelegateCreate, fakeConfigCreate);
            var verifySignature = new VerifySignatureMiddleware(requestDelegateVerify, fakeConfigVerify);

            var fakeHttpContext = new DefaultHttpContext();

            // Act
            await createSignature.InvokeAsync(fakeHttpContext);
            await verifySignature.InvokeAsync(fakeHttpContext);

            // Assert
            Assert.True(nextWasCalledCreate);
            Assert.False(nextWasCalledVerify);
        }
    }
}
