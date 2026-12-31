using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 微信支付分通知报文
    /// </summary>
    public class WxPointNoSecNotify:  IPayNotify
    {
        /// <summary>
        /// 公众号appid
        /// </summary>
        [HttpParam("appid")]
        public string appid { get; set; }

        /// <summary>
        /// 子商户应用ID
        /// </summary>
        [HttpParam("sub_appid")]
        public string sub_appid { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("sp_mchid")]
        public string sp_mchid { get; set; }
        /// <summary>
        /// 子商户号
        /// </summary>
        [HttpParam("sub_mchid")]
        public string sub_mchid { get; set; }
        /// <summary>
        /// 服务描述
        /// </summary>
        [HttpParam("description")]
        public string description { get; set; }
        /// <summary>
        /// 订单创建时间
        /// </summary>
        [HttpParam("create_time")]
        public string create_time { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string out_trade_no { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        [HttpParam("transaction_id")]
        public string transaction_id { get; set; }

        /// <summary>
        /// 交易状态,SUCCESS：支付成功,ACCEPTED：已接收，等待扣款,PAY_FAIL：支付失败(其他原因，如银行返回失败)，REFUND：转入退款
        /// </summary>
        [HttpParam("trade_state")]
        public string trade_state { get; set; }

        /// <summary>
        /// 交易状态描述
        /// </summary>
        [HttpParam("trade_state_description")]
        public string trade_state_description { get; set; }

        /// <summary>
        /// 支付完成时间
        /// </summary>
        [HttpParam("success_time")]
        public string success_time { get; set; }

        /// <summary>
        /// 付款银行
        /// </summary>
        [HttpParam("bank_type")]
        public string bank_type { get; set; }

        /// <summary>
        /// 用户是否已还款
        /// </summary>
        [HttpParam("user_repaid")]
        public string user_repaid { get; set; }

        /// <summary>
        /// 附加数据
        /// </summary>
        [HttpParam("attach")]
        public string attach { get; set; }

        /// <summary>
        /// 交易场景值，目前支持PARKING：车场停车场景
        /// </summary>
        [HttpParam("trade_scene")]
        public string trade_scene { get; set; }
        /// <summary>
        /// 停车场景信息
        /// </summary>
        public WxPointParkingModel parking_info { get; set; }

        /// <summary>
        /// 支付者信息
        /// </summary>
        public WxPointPayerInfo payer { get; set; }

        /// <summary>
        /// 订单金额信息
        /// </summary>
        public WxPointAmountInfo amount { get; set; }

        /// <summary>
        /// 优惠信息
        /// </summary>
        public List<WxPointPromotion> promotion_detail { get; set; }

        /// <summary>
        /// 获取付款银行类型
        /// </summary>
        /// <returns></returns>
        private PayBankType GetPayBankType()
        {
            PayBankType payBankType = PayBankType.None;
            if (string.IsNullOrEmpty(bank_type))
            {
                return payBankType;
            }
            try
            {
                payBankType = (PayBankType)System.Enum.Parse(typeof(PayBankType), bank_type);
            }
            catch
            {
                payBankType = PayBankType.UnKnow;
            }
            return payBankType;
        }
        public int GetAccountVersion()
        {

            int accountVersion = 0;

            if (string.IsNullOrEmpty(attach))
            {
                return accountVersion;
            }
            var ary = attach.Split('_');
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
                    accountVersion = version;
                    break;
                }
            }
            return accountVersion;
        }

        public decimal GetAmount()
        {
            return (decimal)(amount.total / 100.00);
        }

        public string GetOutTradeNo()
        {
            return out_trade_no;
        }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify()
            {
                TimeEnd = DateTime.Parse(success_time),
                AccountVersion = GetAccountVersion(),
                Buyer = payer.sub_openid,
                Channel = channel,
                OutTradeNo = this.out_trade_no,
                SellerId = sub_mchid,
                TradeState =trade_state,
                TransactionId = this.transaction_id,
            };
        }
    }
}
