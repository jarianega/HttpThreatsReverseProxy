using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System.Text;

namespace Signature
{
    public class DataHelper
    {
        public static async Task<byte[]> GetDataAsync(HttpRequest request)
        {
            request.EnableBuffering();

            try
            {
                var data = new List<byte>();

                data.AddRange(Encoding.UTF8.GetBytes(request.GetEncodedPathAndQuery()));

                data.AddRange(await GetBodyBytesAsync(request));

                return data.ToArray();
            } finally
            {
                request.Body.Position = 0;
            }
        }

        private static async Task<byte[]> GetBodyBytesAsync(HttpRequest request)
        {
            using var requestBodyStream = new MemoryStream();
            await request.Body.CopyToAsync(requestBodyStream, CancellationToken.None);
            requestBodyStream.Seek(0, SeekOrigin.Begin);
            return requestBodyStream.ToArray();
        }
    }
}