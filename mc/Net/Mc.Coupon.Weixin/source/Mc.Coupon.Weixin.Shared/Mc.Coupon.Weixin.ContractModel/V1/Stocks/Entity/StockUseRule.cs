namespace Mc.Coupon.Weixin.ContractModel.V1.Stocks
{
    /// <summary>
    /// 券规则
    /// </summary>
    public class StockUseRule
    {
        /// <summary>
        /// 最大发券数
        /// </summary>
        public int max_coupons { get; set; }
        /// <summary>
        /// 总消耗金额上限，单位分
        /// </summary>
        public int max_amount { get; set; }
        /// <summary>
        /// 单天最高消耗金额，单位分
        /// </summary>
        public int max_amount_by_day { get; set; }
        /// <summary>
        /// 单天最高发券数
        /// </summary>
        public int max_coupon_by_day { get; set; }
        /// <summary>
        /// 固定面额发券批次特定信息
        /// </summary>
        public FixedNormalCoupon fixed_normal_coupon { get; set; }
        /// <summary>
        /// 是否无资金流ture-是；false-否
        /// </summary>
        public bool no_cash { get; set; }
        /// <summary>
        /// 单用户领券限制
        /// </summary>
        public int max_coupons_per_user { get; set; }
        /// <summary>
        /// 券类型：NORMAL-满减券；CUT_TO-减至券
        /// </summary>
        public string coupon_type { get; set; }
        /// <summary>
        /// 订单优惠标记
        /// </summary>
        public string[] goods_tag { get; set; }
        /// <summary>
        /// 默认不限制，值为：	小程序支付-MICROAPP、	APP支付-APPPAY、	免密支付-PPAY、付款码支付-CARD、人脸支付-FACE、（公众号、扫码等）-OTHER
        /// </summary>
        public int[] trade_type { get; set; }
        /// <summary>
        /// 可与其他券叠加使用：ture-是；false-否
        /// </summary>
        public bool combine_use { get; set; }
    }
}
