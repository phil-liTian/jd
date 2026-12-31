using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliNoSecAgreementQueryRequest : AliNoSecPayData<NoSecAgreementQueryContent>
    {
        public AliNoSecAgreementQueryRequest()
        {
            Method = "alipay.eco.mycar.parking.agreement.query";
        }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            BizContent = new NoSecAgreementQueryContent
            {
                CarNumber = "",
                Version = "v2.1"
            };
        }
    }

    public class NoSecAgreementQueryContent
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        [JsonProperty("car_number")]
        public string CarNumber { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [JsonProperty("ver")]
        public string Version { get; set; }
    }
}
