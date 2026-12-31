using System.Net;

namespace Mc.Mall.MP.WebSite.Util
{
    public class HttpRequestHelper
    {
        public static async Task<string> GetResponse(string url, Dictionary<string, string> parameters, CookieCollection cookies=null)
        {
            using (var handler = new HttpClientHandler())
            {
                if (cookies != null)
                {
                    handler.CookieContainer = new CookieContainer();
                    handler.CookieContainer.Add(cookies);
                }

                using (var client = new HttpClient(handler))
                {
                    var content = new FormUrlEncodedContent(parameters);
                    var response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    return await response.Content.ReadAsStringAsync();
                }
            }
        }
    }
}
