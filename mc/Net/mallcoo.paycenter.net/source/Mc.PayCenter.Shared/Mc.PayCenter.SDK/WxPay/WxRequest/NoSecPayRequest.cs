using Mc.PayCenter.Entity;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.WxPay.WxRequest
{
    public class NoSecPayRequest : WxPayModel
    {
        public NoSecPayRequest()
        {
            Url = WxPayConfig.NosecPayUrl;
        }

        protected override void SetOrderData<T>(T order)
        {
            PaymentOrder payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new WxPayException($"应传入{nameof(PaymentOrder)}的实例");
            CreateIp = "127.0.0.1";
            //TimeStart = payOrder.CreateTime.ToString("yyyyMMddHHmmss");
            //if (payOrder.ExpireTime <= DateTime.Now.AddMinutes(6))
            //    TimeExpire = DateTime.Now.AddMinutes(6).ToString("yyyyMMddHHmmss");
            //else
            //    TimeExpire = payOrder.ExpireTime.ToString("yyyyMMddHHmmss");
            NotifyUrl = Util.GlobalConfigContainerUtil.Instance().WxNoSecNotifyUrl;
            Body = payOrder.OrderDes;
            OutTradeNo = payOrder.Id;
            TotalFee = (int)(payOrder.Amount * 100);
            Attach = $"{payOrder.Body}accountversion={payOrder.PayAccountVersion}";
            SignType = "HMAC-SHA256";
            //微信无感支付2.0接口需要的参数
            this.Version = "2.0";
        }
        [HttpParam("body")]
        public string Body { get; set; }
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }
        [HttpParam("spbill_create_ip")]
        public string CreateIp { get; set; }
        //[HttpParam("start_time")]
        //public string TimeStart { get; set; }
        //[HttpParam("end_time")]
        //public string TimeExpire { get; set; }
        [HttpParam("notify_url")]
        public string NotifyUrl { get; set; }

        [HttpParam("trade_type")]
        public string TradeType => "PAP";
        [HttpParam("attach")]
        public string Attach { get; set; }
        /// <summary>
        /// 交易场景
        /// </summary>
        [HttpParam("trade_scene")]
        public string TradeScene => "PARKING";
        [HttpParam("scene_info")]
        public string SceneInfo { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        [HttpParam("version")]
        public string Version { get; set; }
    }

    public class SceneInfo
    {
        [JsonProperty("charging_time")]
        public string ChargingTime { get; set; }
        [JsonProperty("plate_number")]
        public string PlateNumber { get; set; }
        [JsonProperty("parking_name")]
        public string ParkingName { get; set; }
        [JsonProperty("start_time")]
        public string StartTime { get; set; }
    }
}
