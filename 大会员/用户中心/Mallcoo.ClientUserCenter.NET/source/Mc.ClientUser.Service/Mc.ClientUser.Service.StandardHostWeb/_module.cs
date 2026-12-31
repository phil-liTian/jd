using System.Text;
using Newtonsoft.Json;

namespace Mc.ClientUser.Service.StandardHostWeb
{
    internal static class ext
    {
        /// <summary>
        /// 获取请求参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        internal static async Task<T> ReadContentFromBodyAsync<T>(this HttpRequest request) where T : Raven.Rpc.IContractModel.RequestModel
        {
            try
            {
                request.EnableBuffering();
                if (request.Body.CanSeek)
                {
                    request.Body.Position = 0;
                    using var stream = new MemoryStream();
                    await request.BodyReader.CopyToAsync(stream);
                    stream.Position = 0;
                    using var reader = new StreamReader(stream, Encoding.UTF8);
                    var body = await reader.ReadToEndAsync();
                    if (string.IsNullOrWhiteSpace(body))
                    {
                        return null;
                    }

                    return JsonConvert.DeserializeObject<T>(body);
                }
                return null;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
