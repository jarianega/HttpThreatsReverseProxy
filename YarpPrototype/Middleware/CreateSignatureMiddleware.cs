using Signature;
using System.Security.Cryptography;

namespace YarpPrototype.Middleware;

public class CreateSignatureMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public CreateSignatureMiddleware(
        RequestDelegate next,
        IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var privateKey = _config["ProxySignaturePrivateKey"];

        if (string.IsNullOrEmpty(privateKey))
        {
            throw new InvalidOperationException("Missing private key.");
        }

        using var algorithm = SHA256.Create();

        var data = await DataHelper.GetDataAsync(context.Request);
        var hash = algorithm.ComputeHash(data);

        // Generate signature
        using var rsa = RSA.Create();
        rsa.FromXmlString(privateKey);

        var rsaFormatter = new RSAPKCS1SignatureFormatter(rsa);
        rsaFormatter.SetHashAlgorithm(nameof(SHA256));

        var signedHash = rsaFormatter.CreateSignature(hash);

        context.Request.Headers["X-Proxy-Signature"] = Convert.ToBase64String(signedHash);

        await _next(context);
    }
}
public static class SignatureMiddlewareExtensions
{
    public static IApplicationBuilder UseSignature(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CreateSignatureMiddleware>();
    }
}