using Mc.PayCenter.OffLineContract.LaKaLa;
using Mc.PayCenter.OffLineContract.Request;
using Mc.PayCenter.OffLineContract.Response;
using System;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol;

namespace Mc.PayCenter.OffLineClient
{
    public class Service
    {
        private static RpcHttpClient _client;
        /// <summary>
        /// 初始化支付中心
        /// </summary>
        public static void Init(RpcHttpClient client)
        {
            _instance = new Service(client);
        }

        private Service(RpcHttpClient client)
        {
            _client = client;
        }

        private static Service _instance;
        /// <summary>
        /// 单例
        /// </summary>
        public static Service Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行Service.Init()初始化");
                }
                return _instance;
            }
        }
        /// <summary>
        /// 阿里线下交易通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OffLineResponse> AliTrade(AliOffLineOrderRequest request)
        {
            return _client.PostAsync<AliOffLineOrderRequest, OffLineResponse>("OffLineCallback/AliTrade", request);
        }
        /// <summary>
        /// 支付宝天猫云mall线下交易通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OffLineResponse> AliTmallTrade(AliTmallOffLineOrderRequest request)
        {
            return _client.PostAsync<AliTmallOffLineOrderRequest, OffLineResponse>("OffLineCallback/AliTmallTrade", request);
        }
        /// <summary>
        /// 同步订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse> LakalaSyncOrder(SyncOrderRequest request)
        {
            return _client.PostAsync<SyncOrderRequest, LaResponse>("OffLineCallback/LakalaSyncOrder", request);
        }
        /// <summary>
        /// 同步交易结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse> LakalaSyncPayResult(SyncPayResultRequest request)
        {
            return _client.PostAsync<SyncPayResultRequest, LaResponse>("OffLineCallback/LakalaSyncPayResult", request);
        }
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse<OrderQueryResponse>> LakalaOrderQuery(OrderQueryRequest request)
        {
            return _client.PostAsync<OrderQueryRequest, LaResponse<OrderQueryResponse>>("OffLineCallback/LakalaOrderQuery", request);
        }
        /// <summary>
        /// 退款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse<RefundResponse>> LakalaRefund(RefundRequest request)
        {
            return _client.PostAsync<RefundRequest, LaResponse<RefundResponse>>("OffLineCallback/LakalaRefund", request);
        }
        /// <summary>
        /// 同步退款结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse> LakalaSyncRefundResult(RefundResultRequest request)
        {
            return _client.PostAsync<RefundResultRequest, LaResponse>("OffLineCallback/LakalaSyncRefundResult", request);
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse<RefundQueryResponse>> LakalaRefundQuery(RefundQueryRequest request)
        {
            return _client.PostAsync<RefundQueryRequest, LaResponse<RefundQueryResponse>>("OffLineCallback/LakalaRefundQuery", request);
        }
        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse<CreateOrderResponse>> LakalaCreate(CreateOrderRequest request)
        {
            return _client.PostAsync<CreateOrderRequest, LaResponse<CreateOrderResponse>>("OffLineCallback/LakalaCreate", request);
        }
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<LaResponse> LakalaCancelOrder(CancelOrderRequest request)
        {
            return _client.PostAsync<CancelOrderRequest, LaResponse>("OffLineCallback/LakalaCancelOrder", request);
        }
        /// <summary>
        /// 微信线下交易通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<OffLineResponse> WxTrade(WxOffLineOrderRequest request)
        {
            return _client.PostAsync<WxOffLineOrderRequest, OffLineResponse>("OffLineCallback/WxTrade", request);
        }
    }
}
