using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay.pay
{
    public class PayOrderNotifyResponse
    {
        /// <summary>
        /// 支付状态
        /// </summary>
        public int PayState { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public int? Amount { get; set; }
        /// <summary>
        /// 卖家账号
        /// </summary>
        public string SellerId { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        public string TradeState { get; set; }
        /// <summary>
        /// 交易完成时间
        /// </summary>
        public DateTime? TimeEnd { get; set; }
        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 支付订单号流水
        /// </summary>
        public string FlowId { get; set; }
        /// <summary>
        /// 购买者
        /// </summary>
        public string Buyer { get; set; }
        /// <summary>
        /// 购买者uid
        /// </summary>
        public string BuyerUid { get; set; }
        /// <summary>
        /// 外部订单号
        /// </summary>
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 支付账号版本号
        /// </summary>
        public int? AccountVersion { get; set; }
        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 付款银行类型
        /// </summary>
        public int? PayBankType { get; set; }
        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankInfo { get; set; }

        /// <summary>
        /// 通知返回内容
        /// </summary>
        public string NotifyBackContent { get; set; }

        /// <summary>
        /// 通知返回类型
        /// </summary>
        public int? NotifyBackType { get; set; }

        /// <summary>
        /// Http协议状态码
        /// </summary>
        public int? HttpStatusCode { get; set; }
    }
}
