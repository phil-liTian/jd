using Mc.Invite.AllAPIClient.Entity;
using Mc.OuterAPI.AllClient.Entity;
using Mc.OuterAPI.AllClient.Entity.SteamerTicket;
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

namespace Mc.OuterAPI.AllClient
{
    public partial class APIClientV3
    {


        #region 定义
        private static ConcurrentDictionary<string, APIClientV3> cache = new ConcurrentDictionary<string, APIClientV3>();
        private static APIClientV3 _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClientV3 GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行CustomAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion

        #region 初始化

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClientV3(RpcHttpClient client)
        {
            _client = client;
            _client.RequestContentDataHandler += APIClient_RequestContentDataHandler;
            _client.OnRequest += _client_OnRequest;
            _client.OnResponse += _client_OnResponse;
            _client.OnError += _client_OnError;

        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClientV3(client);
        }

        #endregion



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


        #region 接口列表
        /// <summary>
        /// 客运系统同步
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="goodsId"></param>
        /// <param name="businessType"></param>
        /// <returns></returns>
        public async Task<StandardResponseModel<SteamerTicketBaseResponse>> SteamerTicketInformationNotify(SteamerTicketRequest request)
        {
            string methodPath = "SteamerTicket/VisitorSynchronization";
            return await _client.PostAsync<SteamerTicketRequest, StandardResponseModel<SteamerTicketBaseResponse>>(methodPath, request);
        }
        #endregion 接口列表

    }

}
