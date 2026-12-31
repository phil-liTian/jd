namespace Mallcoo.LiteApp.Business.Http
{
    /// <summary>
    /// http客户端的方法
    /// </summary>
    public class HttpUtil
    {
        private static HttpClient httpClient = new HttpClient()
        {
            Timeout = TimeSpan.FromMilliseconds(5000)
        };

        public async static Task<string> GetAsync(string url)
        {
            return await httpClient.GetStringAsync(url);
        }
    }
}
