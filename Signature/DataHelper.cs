using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System.Text;

namespace Signature
{
    public class DataHelper
    {
        public static async Task<byte[]> GetDataAsync(HttpRequest request)
        {
            var data = new List<byte>();

            data.AddRange(Encoding.UTF8.GetBytes(request.GetEncodedPathAndQuery()));

            //data.AddRange(request.Headers
            //    .Where(x => x.Key != "X-Proxy-Signature")
            //    .SelectMany(y => Encoding.UTF8.GetBytes(y.Key)
            //        .Union(Encoding.UTF8.GetBytes(y.Value))));

            data.AddRange(await GetBodyBytesAsync(request));

            return data.ToArray();
        }

        private static async Task<byte[]> GetBodyBytesAsync(HttpRequest request)
        {
            using var requestBodyStream = new MemoryStream();
            await request.Body.CopyToAsync(requestBodyStream);
            requestBodyStream.Seek(0, SeekOrigin.Begin);
            return requestBodyStream.ToArray();
        }
    }
}