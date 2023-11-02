using Signature;
using System.Security.Cryptography;

namespace YarpPrototype;

public class CreateSignatureMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfigurationRoot _config;

    public CreateSignatureMiddleware(
        RequestDelegate next,
        IConfigurationRoot  config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        using var alg = SHA256.Create();

        var data = DataHelper.GetData(context.Request);
        var hash = alg.ComputeHash(data);

        // Generate signature
        using var rsa = RSA.Create();
        rsa.FromXmlString(_config["ProxySignaturePrivateKey"]);

        var rsaFormatter = new RSAPKCS1SignatureFormatter(rsa);
        rsaFormatter.SetHashAlgorithm(nameof(SHA256));

        var signedHash = rsaFormatter.CreateSignature(hash);

        context.Request.Headers["X-Proxy-Signature"] = Convert.ToBase64String(signedHash);

        await _next(context);
    }
}
public static class SignatureMiddlewareExtensions
{
    public static IApplicationBuilder UseSignatureMiddleware(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CreateSignatureMiddleware>();
    }
}