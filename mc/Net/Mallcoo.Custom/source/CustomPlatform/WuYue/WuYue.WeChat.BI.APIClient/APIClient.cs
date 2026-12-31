using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.BI.APIClient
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
        public APIClient(RpcHttpClient rpcHttpClient, string environmentType, long projectId)
        {
            _client = rpcHttpClient;
            BIAPIData.Init(environmentType);
            ProjectID = projectId;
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

        public static void Init(RpcHttpClient rpcHttpClient, string environmentType, long projectId)
        {
            _Init = new APIClient(rpcHttpClient, environmentType, projectId);
        }

        public async Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BIRequest
            where TResponse : BIResponse
        {
            request.APIId = BIAPIData.BIAPIID[request.APIKey];
            request.ProjectId = ProjectID;
            return await _client.PostAsync<TRequest, TResponse>(request.Action, request);
        }
    }
}
