using System.Threading.Tasks;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 支付单处理服务
    /// </summary>
    public interface IPaymentOrderService
    {
        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="delay"></param>
        /// <returns></returns>
        Task<PayOrderResponse> CreatePayOrder(PayOrderRequest request, bool delay = false);

        /// <summary>
        /// 微信支付参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayParams> GetPayParams(PayRequest request);

        /// <summary>
        /// 查询支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayOrderResponse> QueryOrder(OrderQueryRequest request);
        /// <summary>
        /// 查询支付单支付状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayOrderStatus> OrderStateQuery(OrderQueryRequest request);
        /// <summary>
        /// 关闭支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> CloseOrder(OrderQueryRequest request);

        /// <summary>
        /// 获取微信公众号支付账户信息（用于支付时获取openid）
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<PayAccountResponse> GetMpAccount(string orderNo, int channel = (int)PayChannel.WxMpPay);

        /// <summary>
        /// 通过商场ID和应用类型获取账号信息,只提供微信公众号的服务商模式使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayAccountWxMpResponse> GetPayAccountWxMp(PayAccountWxMpRequest request);
        /// <summary>
        /// 获取支付单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayOrderLogResponse> PayOrderInfoQuery(OrderLogRequest request);

        Task<AliPayAccount> GetAliPayAccount(string orderNo);
        /// <summary>
        /// 获取通用支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayAccountCommonResponse> GetPayAccountCommon(PayAccountCommonRequest request);
        /// <summary>
        /// 获取微信商圈支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayAccountWxMpResponse> GetWxMchPayAccount(WxMchIdRequest request);

        /// <summary>
        /// 上传支付参数结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request);
        /// <summary>
        /// 订单统一关闭
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> UnifiedClosedOrder(OrderUnifiedClosedRequest request);
    }
}
