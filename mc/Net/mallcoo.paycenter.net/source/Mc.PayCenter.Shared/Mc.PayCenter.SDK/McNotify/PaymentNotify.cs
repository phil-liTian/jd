namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// 支付通知所需参数
    /// </summary>
    public class PaymentNotify
    {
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
        public DateTime TimeEnd { get; set; }
        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 购买者ID
        /// </summary>
        public string Buyer { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BuyerUid { get; set; }
        /// <summary>
        /// 支付中心交易流水号
        /// </summary>
        public string FlowId;
        /// <summary>
        /// 商家订单号
        /// </summary>
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 支付账号版本号
        /// </summary>
        public int AccountVersion { get; set; }
        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }

        #region 新增字段，付款银行类型

        /// <summary>
        /// 付款银行类型
        /// </summary>
        public int PayBankType { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankInfo { get; set; }

        #endregion

        /// <summary>
        /// 通知返回内容
        /// </summary>
        public string NotifyBackContent { get; set; }

        /// <summary>
        /// 通知返回类型
        /// </summary>
        public int NotifyBackType { get; set; }
        /// <summary>
        /// Http协议状态码
        /// </summary>
        public int HttpStatusCode { get; set; }
        /// <summary>
        /// 需要支付完成处理
        /// </summary>
        public bool NeedPayCompleted { get; set; }

        /// <summary>
        /// 是否使用了优惠(暂时只有微信GoodsTag)
        /// </summary>
        public int UsedFavourStatus { get; set; }


        public PaymentNotify()
        {
            PayBankType = -1;
            BankInfo = "";
            NeedPayCompleted = false;
            UsedFavourStatus = 0;
        }
    }
}
