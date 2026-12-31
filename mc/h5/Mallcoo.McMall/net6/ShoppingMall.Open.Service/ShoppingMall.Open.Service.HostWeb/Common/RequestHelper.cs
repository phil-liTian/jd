using Confluent.Kafka;

namespace ShoppingMall.Open.Service.HostWeb.Common
{
    /// <summary>
    /// 请求参数
    /// </summary>
    public static class RequestHelper
    {
        /// <summary>
        /// 获取请求头信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetHeaderDict(this HttpRequest request)
        {
            Dictionary<string, string> headDict = new Dictionary<string, string>();
            if (request.Headers != null)
            {
                foreach (var item in request.Headers.Keys)
                {
                    if (!item.StartsWith("Byte-"))
                    {
                        continue;
                    }
                    headDict.Add(item, request.Headers[item].ToString());
                }
            }
            return headDict;
        }

        /// <summary>
        /// 获取请求参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<string> GetRequestBody(HttpRequest request) {
            try
            {
                request.Body.Seek(0, 0);
                var req = request.Body;
                string bodyAsText = "";
                using (var reader = new StreamReader(req))
                {
                    bodyAsText = await reader.ReadToEndAsync();
                }
                return bodyAsText;
            }
            catch (Exception)
            {

                return "";
            }
          
        }
    }
}
