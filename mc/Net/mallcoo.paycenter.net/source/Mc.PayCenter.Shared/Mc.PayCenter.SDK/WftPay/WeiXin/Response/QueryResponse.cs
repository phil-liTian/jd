using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Response
{
    /// <summary>
    /// 查询订单响应
    /// </summary>
    public class QueryResponse : ResponseBase
    {
        /// <summary>
        /// 交易状态	 SUCCESS—支付成功REFUND—转入退款NOTPAY—未支付CLOSED—已关闭REVERSE—已冲正REVOK—已撤销
        /// </summary>
        [HttpParam("trade_state")]
        public string TradeState { get; set; }

        /// <summary>
        /// 交易类型 pay.weixin.jspay
        /// </summary>
        [HttpParam("trade_type")]
        public string TradeType { get; set; }

        /// <summary>
        /// 用户在商户 appid 下的唯一标识
        /// </summary>
        [HttpParam("openid")]
        public string OpenId { get; set; }

        /// <summary>
        /// 用户是否关注公众账号，Y-关注，N-未关注，仅在公众账号类型支付有效
        /// </summary>
        [HttpParam("is_subscribe")]
        public string IsSubscribe { get; set; }

        /// <summary>
        /// 平台交易号
        /// </summary>
        [HttpParam("transaction_id")]
        public string TransactionId { get; set; }
        /// <summary>
        /// 	第三方订单号（支付成功后会返回，没支付则不会）
        /// </summary>
        [HttpParam("out_transaction_id")]
        public string OutTransactionId { get; set; }

        /// <summary>
        /// 商户系统内部的定单号，32个字符内、可包含字母
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 总金额，以分为单位，不允许包含任何字、符号
        /// </summary>
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }

        /// <summary>
        /// 现金券支付金额 小于等于订单总金额， 订单总金额-现金券金额为现金支付金额
        /// </summary>
        [HttpParam("coupon_fee")]
        public int CouponFee { get; set; }

        /// <summary>
        /// 货币类型，符合 ISO 4217 标准的三位字母代码，默认人民币：CNY
        /// </summary>
        [HttpParam("fee_type")]
        public string FeeType { get; set; }

        /// <summary>
        /// 商家数据包，原样返回
        /// </summary>
        [HttpParam("attach")]
        public string Attach { get; set; }

        /// <summary>
        /// 银行类型
        /// </summary>
        [HttpParam("bank_type")]
        public string BankType { get; set; }

        /// <summary>
        /// 银行订单号，若为微信支付则为空
        /// </summary>
        [HttpParam("bank_billno")]
        public string BankBillNo { get; set; }

        /// <summary>
        /// 支付完成时间，格式为yyyyMMddHHmmss，如2009年12月27日9点10分10秒表示为20091227091010。时区为GMT+8 beijing。该时间取自平台服务器
        /// </summary>
        [HttpParam("time_end")]
        public DateTime TimeEnd { get; set; }

        public PaymentNotify ToNotify()
        {
            var notify=new PaymentNotify
            {
                Buyer = OpenId,
                Channel = (int)PayChannel.WftWx,
                OutTradeNo = OutTradeNo,
                SellerId = MchId,
                TransactionId = !string.IsNullOrEmpty(OutTransactionId) ? OutTransactionId : TransactionId,
                TradeState = TradeState,
                AccountVersion = GetAccountVersion(),
                TimeEnd = TimeEnd,
            };
            return notify;
        }
         int GetAccountVersion()
        {
            var ary = Attach.Split(',');
            foreach (var s in ary)
            {
                if (s.IndexOf('=') == -1)
                    continue;
                var sary = s.Split('=');
                if (sary.Length != 2 || sary[0] != "accountversion")
                    continue;
                int version;
                if (int.TryParse(sary[1], out version))
                {
                    return version;
                }
            }
            return 0;
        }
    }
}
