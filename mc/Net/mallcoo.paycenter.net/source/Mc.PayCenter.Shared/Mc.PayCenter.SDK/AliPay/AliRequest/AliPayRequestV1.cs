using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    ///V1版本APP支付参数，（合作商户秘钥）
    /// </summary>
    public class AliPayRequestV1:AliData
    {
        public AliPayRequestV1()
        {
            Service = "mobile.securitypay.pay";
            InputCharSet = "utf-8";
            SignType = "RSA";
            PaymentType = "1";
            NotifyUrl = AliPayConfig.AppNotifyUrlV1;
        }

        /// <summary>
        /// 请求的方法名
        /// </summary>
        [HttpParam("service")]
        public string Service { get; set; }
        /// <summary>
        /// 合作者身份ID
        /// </summary>
        [HttpParam("partner")]
        public string Partner { get; set; }
        /// <summary>
        /// 编码字符集
        /// </summary>
        [HttpParam("_input_charset")]
        public string InputCharSet { get; set; }
        /// <summary>
        /// 签名类型 RSA
        /// </summary>
        [HttpParam("sign_type",false)]
        public string SignType { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign",false)]
        public string Sign { get; set; }
        /// <summary>
        /// 异步通知URL
        /// </summary>
        [HttpParam("notify_url")]
        public string NotifyUrl { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        [HttpParam("subject")]
        public string Subject { get; set; }
        /// <summary>
        /// 支付类型 默认为1
        /// </summary>
        [HttpParam("payment_type")]
        public string PaymentType { get; set; }
        /// <summary>
        /// 卖家邮箱
        /// </summary>
        [HttpParam("seller_id")]
        public string SellerId { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        [HttpParam("total_fee")]
        public decimal TotalFee { get; set; }
        /// <summary>
        /// 商品详情
        /// </summary>
        [HttpParam("body")]
        public string Body { get; set; }
        /// <summary>
        /// 过期时间 15m 表示15分钟
        /// </summary>
        [HttpParam("it_b_pay")]
        public string Expire { get; set; }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if(payOrder == null)
                throw new Exception("订单数据不正确");
            var mins = (payOrder.ExpireTime - payOrder.CreateTime).Minutes;
            Partner = account.AppId;
            SellerId = account.SellerId;
            NotifyUrl = payOrder.Channel == (int)PayChannel.AliAppPayV1
                ? Util.GlobalConfigContainerUtil.Instance().AliAppNotifyUrlV1
                : Util.GlobalConfigContainerUtil.Instance().AliNotifyUrlV1;
            OutTradeNo = payOrder.Id;
            Subject = payOrder.OrderDes;
            Body = $"{payOrder.Body}accountversion={account.Version}";
            TotalFee = payOrder.Amount;
            Expire = $"{mins}m";
            PrivateKey = account.PrivateKey;
        }

        //public string BuildRequestString()
        //{
        //    var sb=new StringBuilder();
        //    sb.Append($"partner={HttpUtility.UrlEncode(Partner,Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"_input_charset={HttpUtility.UrlEncode(InputCharSet, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"sign_type={HttpUtility.UrlEncode(SignType, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"sign={HttpUtility.UrlEncode(Sign, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"notify_url={HttpUtility.UrlEncode(NotifyUrl, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"out_trade_no={HttpUtility.UrlEncode(OutTradeNo, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"subject={HttpUtility.UrlEncode(Subject, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"seller_id={HttpUtility.UrlEncode(SellerId, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"total_fee={HttpUtility.UrlEncode(TotalFee.ToString(), Encoding.GetEncoding(InputCharSet))}&");
        //    if(!string.IsNullOrEmpty(Expire))
        //        sb.Append($"it_b_pay={HttpUtility.UrlEncode(Expire, Encoding.GetEncoding(InputCharSet))}");
        //    sb.Append($"body={HttpUtility.UrlEncode(Body, Encoding.GetEncoding(InputCharSet))}&");
        //    sb.Append($"payment_type={HttpUtility.UrlEncode(Body, Encoding.GetEncoding(InputCharSet))}&");

        //    return sb.ToString();
        //}

        public override void SetSign(string sign)
        {
            Sign = sign;
        }
    }
}
