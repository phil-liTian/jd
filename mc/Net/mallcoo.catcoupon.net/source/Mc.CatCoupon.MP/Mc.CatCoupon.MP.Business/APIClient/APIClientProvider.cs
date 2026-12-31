using Raven.Rpc.HttpProtocol;
using System.Collections.Concurrent;

namespace Mc.CatCoupon.MP.Business
{
    public class APIClientProvider
    {
        ConcurrentDictionary<string, RpcHttpClient> _clients = new ConcurrentDictionary<string, RpcHttpClient>();

        static APIClientProvider _instance = new APIClientProvider();
        public static APIClientProvider Instance
        {
            get { return _instance; }
        }

        private APIClientProvider() { }

        public RpcHttpClient GetClient(string url)
        {
            RpcHttpClient _client;
            if (!_clients.TryGetValue(url, out _client))
            {
                _client = new RpcHttpClient(url);
                _client.ErrorResponseHandler += _client_ErrorResponseHandler;
                _clients.TryAdd(url, _client);
            }
            return _client;
        }

        private object _client_ErrorResponseHandler(Exception ex, RpcContext rpcContext)
        {
            var response = new Mc.CatCoupon.MP.Business.APIClient.Response(-500, ex?.Message, false);
            return response;
        }
    }


}
