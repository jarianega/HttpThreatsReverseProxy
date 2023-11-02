using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System.Text;

namespace Signature
{
    public class DataHelper
    {
        public static byte[] GetData(HttpRequest request)
        {
            var data = new List<byte>();

            data.AddRange(Encoding.UTF8.GetBytes(request.GetEncodedUrl()));

            data.AddRange(request.Headers
                .Where(x => x.Key != "X-Proxy-Signature")
                .SelectMany(y => Encoding.UTF8.GetBytes(y.Key)
                    .Union(Encoding.UTF8.GetBytes(y.Value))));

            data.AddRange(GetBodyBytes(request));

            return data.ToArray();
        }

        private static byte[] GetBodyBytes(HttpRequest request)
        {
            using var requestBodyStream = new MemoryStream();
            request.Body.CopyTo(requestBodyStream);
            requestBodyStream.Seek(0, SeekOrigin.Begin);
            return requestBodyStream.ToArray();
        }
    }
}