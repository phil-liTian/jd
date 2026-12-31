using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Request
{
    public class UnifiedRequest : RequestBase
    {
        public UnifiedRequest(PaymentOrder order , WftWxAccount account,string openid):base(account, "pay.weixin.jspay")
        {
            IsRaw = 1;
            if (account.AppId != "abc")
            {
                SubAppId = account.AppId;
                SubOpenId = openid;
            }
            OutTradeNo = order.Id;
            MchCreateIp = "127.0.0.1";
            TimeStart = order.CreateTime.ToString("yyyyMMddHHmmss");
            if (order.ExpireTime <= DateTime.Now.AddMinutes(6))
                TimeExpire = DateTime.Now.AddMinutes(6).ToString("yyyyMMddHHmmss");
            else
                TimeExpire = order.ExpireTime.ToString("yyyyMMddHHmmss");
            NotifyUrl = Util.GlobalConfigContainerUtil.Instance().WftWxNotifyUrl;
            Body = order.OrderDes;
            OutTradeNo = order.Id;
            TotalFee = (int)(order.Amount * 100);
            Attach = $"{order.Body}accountversion={order.PayAccountVersion}";
        }

        /// <summary>
        /// 原生JS
        /// </summary>
        [HttpParam("is_raw")]
        public int IsRaw { get; set; }

        /// <summary>
        /// 是否小程序支付 	值为1，表示小程序支付；不传或值不为1，表示公众账号内支付
        /// </summary>
        [HttpParam("is_minipg")]
        public int IsMinipg { get; set; }

        /// <summary>
        /// 商户系统内部的订单号 ,32个字符内、 可包含字母,确保在商户系统唯一
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 	终端设备号
        /// </summary>
        [HttpParam("device_info")]
        public string DeviceInfo { get; set; }

        /// <summary>
        /// 商品描述
        /// </summary>
        [HttpParam("body")]
        public string Body { get; set; }

        /// <summary>
        /// 微信用户关注商家公众号的openid（注：使用测试号时此参数置空，即不要传这个参数，使用正式商户号时才传入，参数名是sub_openid，具体请看文档最后注意事项第7点）
        /// </summary>
        [HttpParam("sub_openid")]
        public string SubOpenId { get; set; }

        /// <summary>
        /// 当发起公众号支付时，值是微信公众平台基本配置中的AppID(应用ID)；当发起小程序支付时，值是对应小程序的AppID
        /// </summary>
        [HttpParam("sub_appid")]
        public string SubAppId { get; set; }

        /// <summary>
        /// 商户附加信息，可做扩展参数
        /// </summary>
        [HttpParam("attach")]
        public string Attach { get; set; }

        /// <summary>
        /// 总金额，以分为单位，不允许包含任何字、符号
        /// </summary>
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }

        /// <summary>
        /// 订单生成的机器 IP
        /// </summary>
        [HttpParam("mch_create_ip")]
        public string MchCreateIp { get; set; }

        /// <summary>
        /// 接收平台通知的URL，需给绝对路径，255字符内格式如:http://wap.tenpay.com/tenpay.asp，确保平台能通过互联网访问该地址
        /// </summary>
        [HttpParam("notify_url")]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 订单生成时间，格式为yyyyMMddHHmmss，如2009年12月25日9点10分10秒表示为20091225091010。时区为GMT+8 beijing。该时间取自商户服务器。注：订单生成时间与超时时间需要同时传入才会生效。
        /// </summary>
        [HttpParam("time_start")]
        public string TimeStart { get; set; }

        /// <summary>
        /// 订单失效时间，格式为yyyyMMddHHmmss，如2009年12月27日9点10分10秒表示为20091227091010。时区为GMT+8 beijing。该时间取自商户服务器。注：订单生成时间与超时时间需要同时传入才会生效。
        /// </summary>
        [HttpParam("time_expire")]
        public string TimeExpire { get; set; }

        /// <summary>
        /// 商品标记，微信平台配置的商品标记，用于优惠券或者满减使用
        /// </summary>
        [HttpParam("goods_tag")]
        public string GoodsTag { get; set; }

        /// <summary>
        /// 限定用户使用时能否使用信用卡，值为1，禁用信用卡；值为0或者不传此参数则不禁用
        /// </summary>
        [HttpParam("limit_credit_pay")]
        public int LimitCreditPay { get; set; }
    }
}
