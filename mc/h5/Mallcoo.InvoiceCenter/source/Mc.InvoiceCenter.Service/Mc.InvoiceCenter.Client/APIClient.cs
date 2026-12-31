using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel.O_;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Client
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
                    throw new Exception("请先执行InvoiceCenterAPIClient.Init初始化方法");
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
        /// 微信用户插卡授权(同步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel WxInvoiceAuth(WxAuthRequest request)
        {
            return _client.Post<WxAuthRequest, ResponseModel>(APIUrl.WxAuthUrl, request);
        }

        /// <summary>
        /// 微信用户插卡授权(异步)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> WxInvoiceAuthAsync(WxAuthRequest request)
        {
            return await _client.PostAsync<WxAuthRequest, ResponseModel>(APIUrl.WxAuthUrl, request);
        }

        /// <summary>
        /// 业务下单(预开票)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CreateInvoiceOrderResponse> CreateInvoiceOrderAsync(CreateInvoiceOrderRequest request)
        {
            return await _client.PostAsync<CreateInvoiceOrderRequest, CreateInvoiceOrderResponse>(APIUrl.CreateInvoiceOrder, request);
        }

        /// <summary>
        /// 开具发票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OpenInvoiceResponse> OpenInvoiceAsync(OpenInvoiceRequest request)
        {
            return await _client.PostAsync<OpenInvoiceRequest, OpenInvoiceResponse>(APIUrl.OpenInvoice, request);
        }

        /// <summary>
        /// 查询开票订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryInvoiceOrderResponse> QueryInvoiceOrderAsync(QueryInvoiceOrderRequest request)
        {
            return await _client.PostAsync<QueryInvoiceOrderRequest, QueryInvoiceOrderResponse>(APIUrl.QueryInvoiceOrder, request);
        }

        /// <summary>
        /// 查询开票订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<QueryInvoiceOrderListResponse> QueryInvoiceOrderListAsync(QueryInvoiceOrderListRequest request)
        {
            return await _client.PostAsync<QueryInvoiceOrderListRequest, QueryInvoiceOrderListResponse>(APIUrl.QueryInvoiceOrderList, request);
        }

        /// <summary>
        /// 查询开票状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientApp.Service.ContractModel.ResponseModel<int>> QueryInvoiceStatusAsync(QueryInvoiceStatusRequest request)
        {
            return await _client.PostAsync<QueryInvoiceStatusRequest, ClientApp.Service.ContractModel.ResponseModel<int>>(APIUrl.QueryInvoiceStatus, request);
        }

        #region 第三方开票成功回调

        /// <summary>
        /// 开票回调(票易通)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InvoicePYTNotifyResponse> InvoicePYTNotifyAsync(InvoicePYTNotifyRequest request)
        {
            return await _client.PostAsync<InvoicePYTNotifyRequest, InvoicePYTNotifyResponse>(APIUrl.InvoicePYTNotify, request);
        }

        /// <summary>
        /// 开票作废(票易通)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InvoicePYTNotifyResponse> InvoicePYTCancelAsync(InvoicePYTCancelRequest request)
        {
            return await _client.PostAsync<InvoicePYTCancelRequest, InvoicePYTNotifyResponse>(APIUrl.InvoicePYTCancel, request);
        }

        /// <summary>
        /// O+开票通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InvoiceBackResponse> InvoiceOpenBack(List<InvoiceBackModel> request)
        {
            return await _client.PostAsync<List<InvoiceBackModel>, InvoiceBackResponse>(APIUrl.InvoiceOpenBack, request);
        }

        #endregion
    }
}
