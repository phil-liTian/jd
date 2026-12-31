using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Client
{
    public class APICommonClient
    {
        #region 定义
        private static ConcurrentDictionary<string, APICommonClient> cache=new ConcurrentDictionary<string, APICommonClient>();
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>

        public static APICommonClient GetInstance(string serivceName)
        {
            return cache.GetOrAdd(serivceName, x =>
             {
                 string serivceUrl = ConfigurationManager.AppSettings[serivceName];
                 var rpcClient_CommonService = new Raven.Rpc.HttpProtocol.RpcHttpClient(serivceUrl, timeout: 60000);
                 rpcClient_CommonService.RegistTracing("Custom_ClientApp_API", "定制站点客户端应用API", ConfigurationManager.AppSettings["EnvironmentType"]);
                 return new APICommonClient(rpcClient_CommonService);
             });
        }
        #endregion

        #region 初始化
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APICommonClient(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;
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
        public async Task<TResponse> DoPost<Trequest, TResponse>(string url, Trequest request) where TResponse : class
        {
            return await _client.PostAsync<Trequest, TResponse>(url, request);
        }
    }
}
