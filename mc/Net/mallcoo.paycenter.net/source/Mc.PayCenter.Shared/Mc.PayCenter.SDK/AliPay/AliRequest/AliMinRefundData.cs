using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    /// 支付宝小程序退款参数
    /// </summary>
    public class AliMinRefundData : AliPayData<RefundContent>
    {

        /// <summary>
        /// 授权令牌
        /// </summary>
        [HttpParam("app_auth_token")]
        [JsonProperty("app_auth_token")]
        public string AppAuthToken { get; set; }
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as RefundOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(RefundOrder)}的实例");
            base.Init(order, account);
            Method = "alipay.trade.refund";
            BizContent = new RefundContent
            {
                OutTradeNo = payOrder.PayOrderId,
                RefundAmount = payOrder.RefundAmount,
                RefundDes = payOrder.RefundDes,
                OutRefundNo = payOrder.Id,
                OperatorId = payOrder.OperatorId.ToString()
            };
            AppId = Util.GlobalConfigContainerUtil.Instance().AliMinISVAppId;
        }
    }
}
