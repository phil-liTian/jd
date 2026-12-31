namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 获取单张券明细 内部入参
    /// </summary>
    public class InnerCouponDetailParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户关联ID（例：微信券时是微信Open，支付宝券时是支付宝OpenID）
        /// </summary>
        public string UserRefID { get; set; }

        /// <summary>
        /// 券模板ID（券模块的模板ID）
        /// </summary>
        public long PlatformRuleID { get; set; }

        /// <summary>
        /// 券ID（券模块的券ID）
        /// </summary>
        public long PlatformCouponID { get; set; }

        /// <summary>
        /// 券码（券模块自己的码）
        /// </summary>
        public string PlatformVCode { get; set; }
    }
}
