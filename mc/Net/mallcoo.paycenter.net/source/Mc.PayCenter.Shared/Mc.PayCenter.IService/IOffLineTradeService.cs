using Mc.PayCenter.OffLineContract.LaKaLa;
using Mc.PayCenter.OffLineContract.Request;
using Mc.PayCenter.OffLineContract.Response;

namespace Mc.PayCenter.IService
{
    public interface IOffLineTradeService
    {
        Task<OffLineResponse> AliOrder(AliOffLineOrderRequest order);
        Task<OffLineResponse> AliTmallOrder(AliTmallOffLineOrderRequest order);
        Task<LaResponse<CreateOrderResponse>> CreateOrder(CreateOrderRequest request);
        Task<LaResponse> SyncOrder(SyncOrderRequest request);
        Task<LaResponse> SyncPayResult(SyncPayResultRequest request);
        Task<LaResponse<OrderQueryResponse>> OrderQuery(OrderQueryRequest request);
        Task<LaResponse<RefundResponse>> Refund(RefundRequest request);
        Task<LaResponse> SyncRefund(RefundResultRequest request);
        Task<LaResponse<RefundQueryResponse>> RefundQuery(RefundQueryRequest request);
        Task<LaResponse> CancelOrder(CancelOrderRequest request);
        Task<OffLineResponse> WxOrder(WxOffLineOrderRequest request);
        /// <summary>
        /// 云闪付线下订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<Protocol.PayResponse> YunShanFuOrder(Protocol.YunShanFuTradeRequest request);
        Task<OffLineResponse> MeiTuanTrade(MeiTuanOffLineOrderRequest order);
    }
}
