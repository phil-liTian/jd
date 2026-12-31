using System;
using System.Configuration;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.IContractModel;
using System.Threading.Tasks;

namespace Mc.Custom.HttpClient
{
    public class APIClientV3
    {
        #region 定义
        private static System.Collections.Concurrent.ConcurrentDictionary<string, APIClientV3> cache = new System.Collections.Concurrent.ConcurrentDictionary<string, APIClientV3>();
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>

        public static APIClientV3 GetInstance(string Url)
        {
            return cache.GetOrAdd(Url, x =>
            {
                var rpcClient_UserCenterService = new RpcHttpClient(Url, timeout: 60000);
                //rpcClient_UserCenterService.RegistTracing("Custom_RabbitMQ", "定制站点MQ服务", ConfigurationManager.AppSettings["EnvironmentType"]);
                return new APIClientV3(rpcClient_UserCenterService);
            });
        }
        #endregion

        #region 初始化
        public static void Init()
        {
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClientV3(RpcHttpClient client)
        {
            _client = client;
            //_client.RequestContentDataHandler += APIClient_RequestContentDataHandler;
            _client.OnRequest += _client_OnRequest;
            _client.OnResponse += _client_OnResponse;
            _client.OnError += _client_OnError;

        }

        private void _client_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnResponse(System.Net.Http.HttpResponseMessage response, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            var content = request.Content;
            ;
        }

        private void APIClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                var reqModel = (data as RequestModel);
                if (reqModel != null)
                {
                    reqModel.Header.Token = tokenFunc();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tokenFunc"></param>
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="Trequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TResponse> DoPost<Trequest, TResponse>( Trequest request) where TResponse : class
        {
            return await _client.PostAsync<Trequest, TResponse>("", request);
        }
    }
}
