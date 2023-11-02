using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace Signature;

public class VerifySignatureMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfigurationRoot _config;

    public VerifySignatureMiddleware(
        RequestDelegate next, 
        IConfigurationRoot config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        using var alg = SHA256.Create();

        var data = DataHelper.GetData(context.Request);
        var hash = alg.ComputeHash(data);

        var signedHash = Convert.FromBase64String(context.Request.Headers["X-Proxy-Signature"]);

        using var rsa = RSA.Create();
        rsa.FromXmlString(_config["ProxySignaturePublicKey"]);

        var rsaDeformatter = new RSAPKCS1SignatureDeformatter(rsa);
        rsaDeformatter.SetHashAlgorithm(nameof(SHA256));

        if (!rsaDeformatter.VerifySignature(hash, signedHash))
        {
            return;
        }

        await _next(context);
    }
}
public static class SignatureMiddlewareExtensions
{
    public static IApplicationBuilder UseSignatureMiddleware(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<VerifySignatureMiddleware>();
    }
}