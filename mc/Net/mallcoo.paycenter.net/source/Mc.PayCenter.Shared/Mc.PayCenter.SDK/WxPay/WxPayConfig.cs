using Mc.Mobile.WebSite.Util;

namespace Mc.PayCenter.SDK.WxPay
{
    public struct WxPayConfig
    {
        /// <summary>
        /// 支付通知地址
        /// </summary>
        public static readonly string NotifyUrl =SiteCommon.DomainFormat("//m{env}.mallcoo.cn/api/pay/mppay/mpcallback");

        public static readonly string AppNotifyUrl = SiteCommon.DomainFormat("//m{env}.mallcoo.cn/api/pay/mppay/appcallback");
        /// <summary>
        /// 统一下单接口
        /// </summary>
        public const string UnifiedOrder = "https://api.mch.weixin.qq.com/pay/unifiedorder";
        /// <summary>
        /// 免密代扣接口
        /// </summary>
        public const string NosecPayUrl = "https://api.mch.weixin.qq.com/vehicle/partnerpay/payapply";
        /// <summary>
        /// 订单查询接口
        /// </summary>
        public const string OrderQuery = "https://api.mch.weixin.qq.com/pay/orderquery";
        /// <summary>
        /// 免密代扣订单查询接口
        /// </summary>
        public const string NosecQuery = "https://api.mch.weixin.qq.com/transit/partnerpay/queryorder";
        /// <summary>
        /// 退款申请接口
        /// </summary>
        public const string Refund = "https://api.mch.weixin.qq.com/secapi/pay/refund";
        /// <summary>
        /// 退款查询接口
        /// </summary>
        public const string RefundQuery = "https://api.mch.weixin.qq.com/pay/refundquery";
    }
}
