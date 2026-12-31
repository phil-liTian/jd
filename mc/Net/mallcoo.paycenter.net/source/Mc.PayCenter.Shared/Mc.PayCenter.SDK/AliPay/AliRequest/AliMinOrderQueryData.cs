using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    /// 支付宝小程序订单查询参数
    /// </summary>
    public class AliMinOrderQueryData : AliPayData<QueryContent>
    {
        /// <summary>
        /// 授权令牌
        /// </summary>
        [HttpParam("app_auth_token")]
        [JsonProperty("app_auth_token")]
        public string AppAuthToken { get; set; }


        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            Method = "alipay.trade.query";
            BizContent = new QueryContent
            {
                OutTradeNo = payOrder.Id,
            };
            AppId = Util.GlobalConfigContainerUtil.Instance().AliMinISVAppId;
        }
    }
}
