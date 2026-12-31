using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{

    /// <summary>
    /// 支付宝小程序支付V2版本请求参数
    /// </summary>
    public class AliMinPayV2Request : AliPayData<AliMinPayV2Content>
    {
        /// <summary>
        /// 支付宝服务器通知地址
        /// </summary>
        [HttpParam("notify_url")]
        [JsonProperty("notify_url")]
        public string NotifyUrl { get; set; }
        [HttpParam("return_url")]
        [JsonProperty("return_url")]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 授权令牌
        /// </summary>
        [HttpParam("app_auth_token")]
        [JsonProperty("app_auth_token")]
        public string AppAuthToken { get; set; }

        public AliMinPayV2Request()
        {
            Method = "alipay.trade.create";
            NotifyUrl = Util.GlobalConfigContainerUtil.Instance().AliMinNotifyUrl;
            ReturnUrl = "http://www.mallcoo.cn/";
        }


        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            var time = (payOrder.ExpireTime - payOrder.CreateTime).Minutes;
            BizContent = new AliMinPayV2Content
            {
                Body = $"{payOrder.Body}accountversion={account.Version},aliMinAppId={account.AppId}",
                OutTradeNo = payOrder.Id,
                Subject = payOrder.OrderDes,
                TimeoutExpire = $"{time}m",
                TotalAmount = payOrder.Amount,
                SellerId = account.SellerId,
                BuyerId = "",
                ProductCode= "JSAPI_PAY",
                OpAppid=account.AppId
            };
            AppId = Util.GlobalConfigContainerUtil.Instance().AliMinISVAppId;
        }
    }

    public class AliMinPayV2Content
    {
        /// <summary>
        /// 交易描述
        /// </summary>
        [HttpParam("body")]
        [JsonProperty("body")]
        public string Body { get; set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        [HttpParam("subject")]
        [JsonProperty("subject")]
        public string Subject { get; set; }
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 交易过期时间 60m 表示60分钟
        /// </summary>
        [HttpParam("timeout_express")]
        [JsonProperty("timeout_express")]
        public string TimeoutExpire { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("total_amount")]
        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 收款支付宝ID
        /// </summary>
        [HttpParam("seller_id")]
        [JsonProperty("seller_id")]
        public string SellerId { get; set; }
        /// <summary>
        /// 可打折金额
        /// </summary>
        [HttpParam("discountable_amount")]
        [JsonProperty("discountable_amount")]
        public decimal? DiscountableAmount { get; set; }
        /// <summary>
        /// 买家的支付宝唯一用户号
        /// </summary>
        [HttpParam("buyer_id")]
        [JsonProperty("buyer_id")]
        public string BuyerId { get; set; }
        /// <summary>
        ///商户操作员编号
        /// </summary>
        [HttpParam("operator_id")]
        [JsonProperty("operator_id")]
        public string OperatorId { get; set; }
        /// <summary>
        /// 商户门店编号
        /// </summary>
        [HttpParam("store_id")]
        [JsonProperty("store_id")]
        public string StoreId { get; set; }
        /// <summary>
        /// 商户机具终端编号
        /// </summary>
        [HttpParam("terminal_id")]
        [JsonProperty("terminal_id")]
        public string TerminalId { get; set; }

        /// <summary>
        /// 业务扩展参数
        /// </summary>
        [HttpParam("extend_params")]
        [JsonProperty("extend_params")]
        public ExtendParams ExtendParams { get; set; }

        /// <summary>
        /// 活动埋点参数
        /// </summary>
        [HttpParam("promo_params")]
        [JsonProperty("promo_params")]
        public PromoParams PromoParams { get; set; }


        /// <summary>
        /// 商家和支付宝签约的产品码
        /// </summary>
        [HttpParam("product_code")]
        [JsonProperty("product_code")]
        public string ProductCode { get; set; }


        /// <summary>
        /// 小程序支付中，商户实际经营主体的小程序应用的appid
        /// </summary>
        [HttpParam("op_app_id")]
        [JsonProperty("op_app_id")]
        public string OpAppid { get; set; }

    }
}
