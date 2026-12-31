using Mc.PayCenter.Client;
using Mc.PayCenter.OffLineClient;
using Mc.PayCenter.OffLineContract.Request;
using Mc.PayCenter.OffLineContract.Response;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;

namespace Mc.PayCenter.ClientApp.API
{
    public interface IPayServiceProxy
    {
        Task<PayOrderResponse> GetPayOrderAsync(string id);

        Task<PayResponse<PayParams>> GetPaySignAsync(PayRequest request);
        Task<PayResponse<string>> PayCallBack(CallBackRequest request);
        Task<PayResponse<PayOrderLogResponse>> GetOrderInfo(OrderLogRequest request);
        Task<PayResponse<RefundLogResponse>> GetRefundLog(OrderLogRequest request);
        Task<PayResponse> RefundCallBack(CallBackRequest request);
        Task<PayResponse<string>> CmbSignCallBack(CmbUserSignCallBackRequest request);

        Task<OffLineResponse> ConsumeCallBack(WxOffLineOrderRequest model);

        Task<PayResponse<PayAccountWxMpResponse>> GetWxMchInfo(WxMchIdRequest request);
        /// <summary>
        /// 上传支付参数结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request);
        /// <summary>
        ///统一关闭订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<OrderUnifiedClosedResponse>> UnifiedClosedOrder(OrderUnifiedClosedRequest request);
    }

    public class PayServiceProxy : IPayServiceProxy
    {
        public async Task<PayOrderResponse> GetPayOrderAsync(string id)
        {
            var res = await PayService.Instance.OrderQueryAsync(new Protocol.OrderQueryRequest { OrderNo = id });
            return res.Data;}

        public async Task<PayResponse<PayParams>> GetPaySignAsync(PayRequest request)
        {
            return await PayService.Instance.PayInvokeAsync(request);
        }

        public async Task<PayResponse<string>> PayCallBack(CallBackRequest request)
        {
            return await PayService.Instance.CallBackAsync(request);
        }

        public async Task<PayResponse<string>> CmbSignCallBack(CmbUserSignCallBackRequest request)
        {
            return await PayService.Instance.CmbSignCallBack(request);
        }

        public async Task<PayResponse> RefundCallBack(CallBackRequest request)
        {
            return await PayService.Instance.RefundCallBackAsync(request);
        }
        public Task<PayResponse<PayOrderLogResponse>> GetOrderInfo(OrderLogRequest request)
        {
            return PayService.Instance.GetOrderInfoAsync(request);
        }

        public Task<PayResponse<RefundLogResponse>> GetRefundLog(OrderLogRequest request)
        {
            return PayService.Instance.GetRefundLogsAsync(request);
        }

        public Task<OffLineResponse> ConsumeCallBack(WxOffLineOrderRequest request)
        {
            return Service.Instance.WxTrade(request);
        }

        public Task<PayResponse<PayAccountWxMpResponse>> GetWxMchInfo(WxMchIdRequest request)
        {
            return PayService.Instance.GetWxMchPayAccountAsync(request);
        }

        /// <summary>
        /// 上传获取支付参数结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<PayResponse<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request)
        {
            return PayService.Instance.UploadPayParamsResultAsync(request);
        }
        /// <summary>
        ///统一关闭订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<OrderUnifiedClosedResponse>> UnifiedClosedOrder(OrderUnifiedClosedRequest request)
        {
            return await  PayService.Instance.UnifiedClosedOrderAsync(request);
        }
    }
}
