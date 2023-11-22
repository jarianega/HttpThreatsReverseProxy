using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace Signature;

public class VerifySignatureMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public VerifySignatureMiddleware(
        RequestDelegate next, 
        IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var proxyHeader = context.Request.Headers["X-Proxy-Signature"];

        if (string.IsNullOrEmpty(proxyHeader))
        {
            context.Response.StatusCode = StatusCodes.Status407ProxyAuthenticationRequired;
            return;
        }

        var publicKey = _config["ProxySignaturePublicKey"];

        if (string.IsNullOrEmpty(publicKey))
        {
            throw new InvalidOperationException("Missing public key. Specify a public key in IConfiguration using the property 'ProxySignaturePublicKey'.");
        }

        using var alg = SHA256.Create();

        var data = await DataHelper.GetDataAsync(context.Request);
        var hash = alg.ComputeHash(data);

        var signedHash = Convert.FromBase64String(proxyHeader);

        using var rsa = RSA.Create();
        rsa.FromXmlString(publicKey);

        var rsaDeformatter = new RSAPKCS1SignatureDeformatter(rsa);
        rsaDeformatter.SetHashAlgorithm(nameof(SHA256));

        if (!rsaDeformatter.VerifySignature(hash, signedHash))
        {
            context.Response.StatusCode = StatusCodes.Status407ProxyAuthenticationRequired;
            Console.WriteLine($"Signature could not be verified. Body: {PrintBodyAsync(context.Request.Body)}. Path: {context.Request.Path}.");
            return;
        }

        await _next(context);
    }

    private static async Task<string?> PrintBodyAsync(Stream body)
    {
        using var bodyStream = new StreamReader(body);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEndAsync();
        return await bodyText;
    }
}
public static class SignatureMiddlewareExtensions
{
    public static IApplicationBuilder UseProxySignature(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<VerifySignatureMiddleware>();
    }
}