namespace Mallcoo.LiteApp.Business
{
    public class HttpsImageUtility
    {
        private static HttpClient GetClient()
        {
            var handler = new HttpClientHandler();
            var client = new HttpClient(handler);
            client.Timeout = new TimeSpan(0, 0, 0, 0, 2000);
            return client;
        }

        public static Task<Stream> GetStreamAsync(string imgUrl)
        {
            var client = GetClient();
            return client.GetStreamAsync(imgUrl);
        }

        public static Stream GetStreamSync(string imgUrl)
        {
            return GetStreamAsync(imgUrl).ConfigureAwait(false).GetAwaiter().GetResult();
        }
    }
}
