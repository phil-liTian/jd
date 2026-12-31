using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliNoSecPayRequest : AliNoSecPayData<NoSecContent>
    {
        public AliNoSecPayRequest()
        {
            Method = "alipay.eco.mycar.parking.order.pay";
        }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            BizContent = new NoSecContent
            {
                OutTradeNo = payOrder.Id,
                Subject = payOrder.OrderDes,
                SellerId = account.AppId,//"2088721417218652",//
                CarNumber = "",
                OutParkingId = "",
                ParkingId = "",
                SellerLogonId = account.SellerId,
                TotalFee = payOrder.Amount,
                AgentId = AliPayConfig.ServicePid,
                IsAdvance = true
            };
        }
    }

    public class NoSecContent
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        [JsonProperty("car_number")]
        public string CarNumber { get; set; }
        /// <summary>
        /// 猫酷订单号
        /// </summary>
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 订单标题
        /// </summary>
        [JsonProperty("subject")]
        public string Subject { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        [JsonProperty("total_fee")]
        public decimal TotalFee { get; set; }
        /// <summary>
        /// 卖家账号
        /// </summary>
        [JsonProperty("seller_logon_id")]
        public string SellerLogonId { get; set; }
        /// <summary>
        /// 卖家ID
        /// </summary>
        [JsonProperty("seller_id")]
        public string SellerId { get; set; }
        /// <summary>
        /// 支付宝车场ID
        /// </summary>
        [JsonProperty("parking_id")]
        public string ParkingId { get; set; }
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        [JsonProperty("out_parking_id")]
        public string OutParkingId { get; set; }
        /// <summary>
        /// 返佣的PID
        /// </summary>
        [JsonProperty("agent_id")]
        public string AgentId { get; set; }

        /// <summary>
        /// 车场服务商指定是否开启垫付功能（若需开启，须实现签约支付宝停车垫资协议）：true开启， false不开启(默认)
        /// </summary>
        [JsonProperty("is_advance")]
        public bool IsAdvance { get; set; }
        /// <summary>
        /// 活动埋点参数
        /// </summary>
        [HttpParam("promo_params")]
        [JsonProperty("promo_params")]
        public PromoParams PromoParams { get; set; }
    }
}
