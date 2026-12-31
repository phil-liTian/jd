using System;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay.WxResult
{
    /// <summary>
    /// 微信交易通知及查询订单接口返回结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WechatNotify : WxResult, IPayNotify
    {
        /// <summary>
        /// 付款人
        /// </summary>
        [HttpParam("openid")]
        public string OpenId { get; set; }
        /// <summary>
        /// 是否关注公众号
        /// </summary>
        [HttpParam("is_subscribe")]
        public string IsSubscribe { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        [HttpParam("trade_type")]
        public string TradeType { get; set; }
        /// <summary>
        /// 交易状态,查询订单时返回
        /// </summary>
        [HttpParam("trade_state")]
        public string TradeState { get; set; }

        /// <summary>
        /// 银行卡类型
        /// </summary>
        [HttpParam("bank_type")]
        public string BankType { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }
        /// <summary>
        /// 应结算总金额
        /// </summary>
        [HttpParam("settlement_total_fee")]
        public int SettlementTotalFee { get; set; }
        /// <summary>
        /// 支付币种
        /// </summary>
        [HttpParam("fee_type")]
        public string FeeType { get; set; }
        /// <summary>
        /// 现金支付金额
        /// </summary>
        [HttpParam("cash_fee")]
        public int CashFee { get; set; }
        /// <summary>
        /// 现金支付类型
        /// </summary>
        [HttpParam("cash_fee_type")]
        public string CashFeeType { get; set; }
        /// <summary>
        /// 代金券金额
        /// </summary>
        [HttpParam("coupon_fee")]
        public int CouponFee { get; set; }

        /// <summary>
        /// 代金券数量
        /// </summary>
        [HttpParam("coupon_count")]
        public int CouponCount { get; set; }
        /// <summary>
        /// 代金券ID列表
        /// </summary>
        [HttpParam("coupon_id_0")]
        public string CouponId { get; set; }
        /// <summary>
        /// 代金券金额列表
        /// </summary>
        [HttpParam("coupon_fee_0")]
        public string CouponFees { get; set; }
        /// <summary>
        /// 微信订单号
        /// </summary>
        [HttpParam("transaction_id")]
        public string TransactionId { get; set; }
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 附加字段，原样返回
        /// </summary>
        [HttpParam("attach")]
        public string Attach { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        [HttpParam("time_end")]
        public DateTime TimeEnd { get; set; }
        /// <summary>
        /// 交易状态描述，查询订单时返回
        /// </summary>
        [HttpParam("trade_state_desc")]
        public string TradeStateDesc { get; set; }
        [HttpParam("sub_openid")]
        public string SubOpenId { get; set; }
        [HttpParam("sub_is_subscribe")]
        public string SubIsSubscribe { get; set; }
        [HttpParam("contract_id")]
        public string ContractId { get; set; }
        /// <summary>
        /// 支付账号版本，放在附加字段中
        /// </summary>
        public int AccountVersion { get; set; }


        public void SetAccountVersion()
        {
            if (string.IsNullOrEmpty(Attach))
            {
                return;
            }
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
                    AccountVersion = version;
                    return;
                }
            }
        }
        /// <summary>
        /// 获取付款银行类型
        /// </summary>
        /// <returns></returns>
        private PayBankType GetPayBankType()
        {
            PayBankType payBankType = PayBankType.None;
            if (string.IsNullOrEmpty(BankType))
            {
                return payBankType;
            }
            try
            {
                payBankType = (PayBankType)System.Enum.Parse(typeof(PayBankType), BankType);
            }
            catch
            {
                payBankType = PayBankType.UnKnow;
            }
            return payBankType;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            var paymentNotify = new PaymentNotify
            {
                SellerId = string.IsNullOrEmpty(SubMchId) ? MchId : SubMchId,
                Buyer = string.IsNullOrEmpty(SubOpenId) ? OpenId : SubOpenId,
                OutTradeNo = OutTradeNo,
                TimeEnd = TimeEnd,
                TransactionId = TransactionId,
                TradeState = ResultCode,
                Channel = channel,
                AppId = string.IsNullOrEmpty(SubAppId) ? AppId : SubAppId,
                UsedFavourStatus = CouponCount > 0 && CouponFee > 0 ? (int)UsedFavourStatus.Used : (int)UsedFavourStatus.NotUsed
            };
            //获取付款银行类型
            var payBankEnum = GetPayBankType();
            paymentNotify.BankInfo = BankType;
            paymentNotify.PayBankType = (int)payBankEnum;
            return paymentNotify;
        }

        public int GetAccountVersion()
        {
            if (AccountVersion == 0)
                SetAccountVersion();
            return AccountVersion;
        }

        public string GetOutTradeNo()
        {
            return OutTradeNo;
        }

        public decimal GetAmount()
        {
            return (decimal)(TotalFee / 100.00);
        }
    }
}
