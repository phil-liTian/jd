using System;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 旧版支付宝通知结果
    /// </summary>
    public class AliNotifyV1 : AliData, IPayNotify
    {
        [HttpParam("notify_time")]
        public DateTime NotifyTime { get; set; }
        [HttpParam("notify_type")]
        public string NotifyType { get; set; }
        [HttpParam("notify_id")]
        public string NotifyId { get; set; }
        [HttpParam("sign_type")]
        public string SignType { get; set; }
        [HttpParam("sign")]
        public string Sign { get; set; }
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        [HttpParam("trade_no")]
        public string TradeNo { get; set; }
        [HttpParam("trade_status")]
        public string TradeStatus { get; set; }
        [HttpParam("gmt_create")]
        public DateTime GmtCreateTime { get; set; }
        [HttpParam("gmt_payment")]
        public DateTime GmtPayment { get; set; }
        [HttpParam("gmt_close")]
        public DateTime GmtClose { get; set; }
        [HttpParam("seller_email")]
        public string SellerEmail { get; set; }
        [HttpParam("buyer_email")]
        public string BuyerEmail { get; set; }
        [HttpParam("seller_id")]
        public string SellerId { get; set; }
        [HttpParam("total_fee")]
        public decimal TotalFee { get; set; }
        [HttpParam("body")]
        public string Body { get; set; }
        /// <summary>
        /// 支付账号版本，发起请求时传入
        /// </summary>
        public int AccountVersion { get; set; }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            throw new NotImplementedException();
        }

        public override void SetSign(string sign)
        {
            throw new NotImplementedException();
        }

        public void SetAccountVersion()
        {
            var ary = Body.Split(',');
            foreach (var s in ary)
            {
                if(s.IndexOf('=')==-1)
                    continue;
                var sary = s.Split('=');
                if (sary.Length != 2 || sary[0] != "accountversion")
                    continue;
                int version;
                if (int.TryParse(sary[1], out version))
                {
                    AccountVersion = version;
                    return;
                }
            }
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                SellerId = SellerId,
                Buyer = BuyerEmail,
                Channel = channel,
                OutTradeNo = OutTradeNo,
                TimeEnd = channel== (int)PayChannel.AliAppPayV1?NotifyTime:GmtPayment,
                TradeState = TradeStatus,
                TransactionId = TradeNo,
            };
        }

        public int GetAccountVersion()
        {
            if(AccountVersion==0)
                SetAccountVersion();
            return AccountVersion;
        }

        public string GetOutTradeNo()
        {
            return OutTradeNo;
        }

        public decimal GetAmount()
        {
            return TotalFee;
        }
    }
}
