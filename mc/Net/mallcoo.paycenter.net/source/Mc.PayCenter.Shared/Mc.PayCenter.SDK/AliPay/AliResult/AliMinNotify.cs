using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝小程序通知报文
    /// </summary>
    public class AliMinNotify : AliData,IPayNotify
    {
        [HttpParam("notify_time")]
        public string NotifyTime { get; set; }
        [HttpParam("notify_type")]
        public string NotifyType { get; set; }
        [HttpParam("notify_id")]
        public string NotifyId { get; set; }
        [HttpParam("app_id")]
        public string AppId { get; set; }
        [HttpParam("charset")]
        public string ChartSet { get; set; }
        [HttpParam("version")]
        public string Version { get; set; }
        [HttpParam("sign_type", false)]
        public string SignType { get; set; }
        [HttpParam("sign", false)]
        public string Sign { get; set; }
        [HttpParam("trade_no")]
        public string TradeNo { get; set; }
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        [HttpParam("out_biz_no")]
        public string OutBizNo { get; set; }
        [HttpParam("buyer_id")]
        public string BuyerId { get; set; }
        [HttpParam("buyer_logon_id")]
        public string BuyerLogonId { get; set; }
        [HttpParam("seller_id")]
        public string SellerId { get; set; }
        [HttpParam("seller_email")]
        public string SellerEmail { get; set; }
        [HttpParam("trade_status")]
        public string TradeStatus { get; set; }
        [HttpParam("total_amount")]
        public decimal TotalAmount { get; set; }
        [HttpParam("receipt_amount")]
        public decimal ReceiptAmount { get; set; }
        [HttpParam("invoice_amount")]
        public decimal InvoiceAmount { get; set; }
        [HttpParam("buyer_pay_amount")]
        public decimal BuyerPayAmount { get; set; }
        [HttpParam("point_amount")]
        public decimal PointAmount { get; set; }
        [HttpParam("refund_fee")]
        public decimal RefundFee { get; set; }
        [HttpParam("subject")]
        public string Subject { get; set; }
        [HttpParam("body")]
        public string Body { get; set; }
        [HttpParam("gmt_create")]
        public DateTime GmtCreate { get; set; }
        [HttpParam("gmt_payment")]
        public DateTime GmtPayment { get; set; }
        [HttpParam("gmt_refund")]
        public DateTime GmtRefund { get; set; }
        [HttpParam("gmt_close")]
        public DateTime GmtClose { get; set; }
        [HttpParam("fund_bill_list")]
        public string FundBillList { get; set; }
        [HttpParam("passback_params", false)]
        public int AccountVersion { get; set; }
        /// <summary>
        /// 授权方的appid
        /// </summary>
        [HttpParam("auth_app_id")]
        public string AuthAppId { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            string aliMinAppId = GetAppId();
            return new PaymentNotify
            {
                SellerId = SellerId,
                Buyer = BuyerLogonId,
                Channel = channel,
                OutTradeNo = OutTradeNo,
                TimeEnd = GmtPayment,
                TradeState = TradeStatus,
                TransactionId = TradeNo,
                BuyerUid = BuyerId,
                AppId= !string.IsNullOrEmpty(aliMinAppId) ? aliMinAppId : AuthAppId
            };
        }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            throw new NotImplementedException();
        }

        public override void SetSign(string sign)
        {
            throw new NotImplementedException();
        }

        public int GetAccountVersion()
        {
            if (AccountVersion > 0)
                return AccountVersion;
            var ary = Body.Split(',');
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
                    AccountVersion = version;
                    return version;
                }
            }
            return 0;
        }

        public string GetOutTradeNo()
        {
            return OutTradeNo;
        }

        public decimal GetAmount()
        {
            return TotalAmount;
        }

        private string GetAppId()
        {
            var ary = Body.Split(',');
            foreach (var s in ary)
            {
                if (s.IndexOf('=') == -1)
                    continue;
                var sary = s.Split('=');
                if (sary.Length != 2 || sary[0] != "aliMinAppId")
                    continue;
                string appId = "";
                if (!string.IsNullOrEmpty(sary[1]))
                {
                    appId = sary[1];
                    return appId;
                }
            }
            return "";
        }
    }
}
