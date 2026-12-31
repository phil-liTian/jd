
namespace Mc.Coupon.Weixin.Util
{
    public class WxApiUrls
    {
        /// <summary>
        /// 微信发放代金券API地址
        /// </summary>
        public const string SendCouponApi = "https://api.mch.weixin.qq.com/v3/marketing/favor/users/{openid}/coupons";
        /// <summary>
        /// 微信券批次列表API地址
        /// </summary>
        public const string GetStockListApi = "https://api.mch.weixin.qq.com/v3/marketing/favor/stocks";

        /// <summary>
        /// 微信券详情API地址
        /// </summary>
        public const string GetCouponDetailApi = "https://api.mch.weixin.qq.com/v3/marketing/favor/users/{openid}/coupons/{coupon_id}";
        /// <summary>
        /// 微信券批次详情API地址
        /// </summary>
        public const string GetStockDetailApi = "https://api.mch.weixin.qq.com/v3/marketing/favor/stocks/{stock_id}";
        /// <summary>
        /// 查询代金券可用商户api
        /// </summary>
        public const string GetShopDetailApi = "https://api.mch.weixin.qq.com/v3/marketing/favor/stocks/{stock_id}/merchants";
        /// <summary>
        /// 设置消息通知
        /// </summary>
        public const string SetNotifyUrl = "https://api.mch.weixin.qq.com/v3/marketing/favor/callbacks";

        /// <summary>
        /// 下载批次核销明细API
        /// </summary>
        public const string GetUseFlow = "https://api.mch.weixin.qq.com/v3/marketing/favor/stocks/{stock_id}/use-flow";

        /// <summary>
        /// 下载批次退款明细API
        /// </summary>
        public const string GetRefundFlow = "https://api.mch.weixin.qq.com/v3/marketing/favor/stocks/{stock_id}/refund-flow";
    }
}