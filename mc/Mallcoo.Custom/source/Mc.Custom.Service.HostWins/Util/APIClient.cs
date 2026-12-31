using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.Custom.Service.HostWins.Util;

namespace Mc.Custom.BIAPIClient
{
    public class APIClient
    {
        private long ProjectID;
        private static APIClient _Init;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;
        public static APIClient GetInstance
        {
            get
            {
                if (_Init == null)
                {
                    throw new Exception("请先执行APIClient.Init方法初始化客户端");
                }
                return _Init;
            }
        }
        public APIClient(RpcHttpClient rpcHttpClient, string environmentType)
        {
            _client = rpcHttpClient;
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
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }

        public static void Init(RpcHttpClient rpcHttpClient, string environmentType)
        {
            _Init = new APIClient(rpcHttpClient, environmentType);
        }

        public async Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BaseBIRequest
            where TResponse : BIResponse
        {
            //if (!BIAPIID.APIID.ContainsKey(request.APIKey))
            //{
            //    return new BIResponse() { code = -1, msg = "未配置对应的APIID" } as TResponse;
            //}
            //request.APIId = BIAPIID.APIID[request.APIKey];
            return await _client.PostAsync<TRequest, TResponse>(request.Action, request);
        }

        public async Task<TResponse> BasicAPI<TResponse, TRequest>(string action, TRequest request)
            where TRequest : class
            where TResponse : class
        {
            return await _client.PostAsync<TRequest, TResponse>(action, request);
        }
    }
}
