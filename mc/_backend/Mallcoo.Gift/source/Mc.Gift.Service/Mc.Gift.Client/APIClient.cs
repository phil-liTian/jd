using Mc.Gift.ClientApp.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Client
{
    /// <summary>
    /// 接口客户端
    /// </summary>
    public partial class APIClient
    {
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行ContentAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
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
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tokenFunc"></param>
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }

        /// <summary>
        /// 礼品分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GiftCategoryResponse GetCategoryList(GiftCategoryRequest request)
        {
            var res = _client.Post<GiftCategoryRequest, GiftCategoryResponse>(APIUrl.GetCategoryList, request);
            return res;
        }

        /// <summary>
        /// 礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GiftInfoListResponse GetList(GiftInfoListRequest request)
        {
            var res = _client.Post<GiftInfoListRequest, GiftInfoListResponse>(APIUrl.GetList, request);
            return res;
        }

        /// <summary>
        /// 礼品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GiftInfoDetailResponse Get(GiftInfoDetailRequest request)
        {
            var res = _client.Post<GiftInfoDetailRequest, GiftInfoDetailResponse>(APIUrl.Get, request);
            return res;
        }

        /// <summary>
        /// 礼品列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GiftListResponse GetListV2(GiftListRequest request)
        {
            var res = _client.Post<GiftListRequest, GiftListResponse>(APIUrl.GetListV2, request);
            return res;
        }
        /// <summary>
        /// 兑换礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ExchangeResponse> DoExchange_Open(ExchangeRequest request)
        {
            var result = await _client.PostAsync<ExchangeRequest, ExchangeResponse>(APIUrl.DoExchange_Open, request);
            return result;
        }

        /// <summary>
        /// 兑换礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AuditRefund(AuditRefundRequest request)
        {
            var result = await _client.PostAsync<AuditRefundRequest, ResponseModel>(APIUrl.AuditRefund, request);
            return result;
        }
    }
}
