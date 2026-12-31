namespace Mc.PayCenter.SDK.UnionPay.PayUtils
{
    public static class UnPayConfig
    {
        public static readonly string PayUrl = Util.GlobalConfigContainerUtil.Instance().UnionPayUrl;
        public static readonly string QueryUrl = Util.GlobalConfigContainerUtil.Instance().UnionQueryUrl;
        public static readonly string BackPayUrl = Util.GlobalConfigContainerUtil.Instance().UnionBackUrl;
        public static readonly string PayCallBack = Util.GlobalConfigContainerUtil.Instance().UnionPayNotifyUrl;
        public static readonly string RefundCallBack= Util.GlobalConfigContainerUtil.Instance().UnionRefundNotifyUrl; 
        public const string Version = "5.1.0";
        public const string Encoding = "UTF-8";
        public const string SignMethod = "01";
        public const string TxnSubType = "01";
        public const string ChannelType = "08";
        public const string BackChannalType = "07";
        public const string AccessType = "0";
        
        public const string CurrencyCode = "156";
        public const string BizType = "000201";
        public const string QueryBizType = "000000";
        public const string PayTxnType = "01";
        public const string QueryTxnType = "00";
        public const string RefundTxnType = "04";
        public const string RefundTxnSubType = "00";


    }
}
