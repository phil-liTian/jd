using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay.WxRequest
{
    /// <summary>
    /// 统一下单参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UnifiedOrderData : WxPayModel
    {
        [HttpParam("body")]
        public string Body { get; set; }
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }
        [HttpParam("spbill_create_ip")]
        public string CreateIp { get; set; }
        [HttpParam("time_start")]
        public string TimeStart { get; set; }
        [HttpParam("time_expire")]
        public string TimeExpire { get; set; }

        /// <summary>
        /// 商品标记
        /// </summary>
        [HttpParam("goods_tag")]
        public string GoodsTag { get; set; }

        [HttpParam("notify_url")]
        public string NotifyUrl { get; set; }
        [HttpParam("trade_type")]
        public string TradeType { get; set; }
        [HttpParam("openid")]
        public string OpenId { get; set; }
        [HttpParam("sub_openid")]
        public string SubOpenId { get; set; }
        [HttpParam("attach")]
        public string Attach { get; set; }

        public UnifiedOrderData()
        {
            Url = WxPayConfig.UnifiedOrder;
        }

        protected override void SetOrderData<T>(T order)
        {
            PaymentOrder payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new WxPayException($"应传入{nameof(PaymentOrder)}的实例");
            CreateIp = "127.0.0.1";
            TimeStart = payOrder.CreateTime.ToString("yyyyMMddHHmmss");
            TimeExpire = payOrder.ExpireTime.ToString("yyyyMMddHHmmss");
            NotifyUrl = GetCallbackUrl(payOrder.Channel);
            Body = payOrder.OrderDes;
            OutTradeNo = payOrder.Id;
            TotalFee = (int)(payOrder.Amount * 100);
            Attach = $"{payOrder.Body}accountversion={payOrder.PayAccountVersion}";
        }
        
        string GetCallbackUrl(int channel)
        {
            switch (channel)
            {
                case (int)PayChannel.WxMpPay:
                    return Util.GlobalConfigContainerUtil.Instance().WxMpNotifyUrl;

                case (int)PayChannel.WxOpenPay:
                    return Util.GlobalConfigContainerUtil.Instance().WxAppNotifyUrl;
                case (int)PayChannel.WxMin:
                    return Util.GlobalConfigContainerUtil.Instance().WxMinNotifyUrl;

            }
            return "";
        }
    }
}