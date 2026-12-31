using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using Repository.IEntity;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    [BsonIgnoreExtraElements]
    public class AliPayRequest : AliPayData<PayBizContent>, IEntity<string>
    {
        /// <summary>
        /// 支付宝服务器通知地址
        /// </summary>
        [HttpParam("notify_url")]
        [JsonProperty("notify_url")]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 前端支付完成跳转页面
        /// </summary>
        [HttpParam("return_url")]
        [JsonProperty("return_url")]
        public string ReturnUrl { get; set; }
        //[HttpParam("prod_code")]
        //public string ProdCode { get; set; }

        private string _serverUrl;

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        public AliPayRequest()
        {
            Method = "alipay.trade.wap.pay";
            NotifyUrl = AliPayConfig.NotifyUrl;
            _serverUrl = AliPayConfig.PayServerUrl;
        }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            var time = (payOrder.ExpireTime - payOrder.CreateTime).Minutes;
            ReturnUrl = payOrder.ReturnUrl;
            NotifyUrl = payOrder.Channel == (int)PayChannel.AliAppPay
                ? Util.GlobalConfigContainerUtil.Instance().AliAppNotifyUrl
                : Util.GlobalConfigContainerUtil.Instance().AliNotifyUrl;
            BizContent = new PayBizContent
            {
                Body = payOrder.Body,
                AccountVersion = account.Version,
                OutTradeNo = payOrder.Id,
                //ProductCode = "QUICK_WAP_PAY",
                Subject = payOrder.OrderDes,
                TimeoutExpire = $"{time}m",
                TotalAmount = payOrder.Amount,
                SellerId = account.SellerId,
            };
        }

        public string BuilderRequestString(bool isApp)
        {
            //待请求参数数组
            var dic = AliPayDataBuilder.GetParamDic(this);
            StringBuilder sbHtml = new StringBuilder();
            //如果不是app支付，则不需要链接地址
            if (!isApp)
                sbHtml.Append($"{_serverUrl}?");
            foreach (var item in dic)
            {
                sbHtml.Append($"{item.Key}={HttpUtility.UrlEncode(item.Value)}&");
            }
            return sbHtml.ToString().TrimEnd('&');
        }

      
    }
    /// <summary>
    /// 支付宝支付参数主体
    /// </summary>
    public class PayBizContent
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
        /// 销售产品码
        /// </summary>
        [HttpParam("product_code")]
        [JsonProperty("product_code")]
        public string ProductCode { get; set; }
        /// <summary>
        /// 支付账号版本
        /// </summary>
        [HttpParam("passback_params")]
        [JsonProperty("passback_params")]
        public int AccountVersion { get; set; }
    }
}
