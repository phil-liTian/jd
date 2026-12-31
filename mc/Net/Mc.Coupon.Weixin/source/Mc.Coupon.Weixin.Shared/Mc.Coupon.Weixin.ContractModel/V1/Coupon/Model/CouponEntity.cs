using Mc.Coupon.Weixin.Enum.WxCoupon;

namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon
{
    public class CouponEntity
    {
        /// <summary>
        /// 微信为创建方商户分配的商户号
        /// </summary>
        public string stock_creator_mchid { get; set; }
        /// <summary>
        /// 批次id
        /// </summary>
        public string stock_id { get; set; }
        /// <summary>
        /// 微信为代金券唯一分配的id
        /// </summary>
        public string coupon_id { get; set; }
        /// <summary>
        /// 单品优惠特定信息
        /// </summary>
        public SingleTypeMsg cut_to_message { get; set; }
        /// <summary>
        /// 代金券名称
        /// </summary>
        public string coupon_name { get; set; }
        /// <summary>
        /// 代金券状态：SENDED-可用，USED-已实扣，EXPIRED-已过期
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 是否无资金流：true-是；false-否
        /// </summary>
        public bool no_cash { get; set; }
        /// <summary>
        /// 使用说明
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 领券时间
        /// </summary>
        public string create_time { get; set; }
        /// <summary>
        /// 券类型：        NORMAL：满减券        CUT_TO：减至券
        /// </summary>
        public string coupon_type { get; set; }
        /// <summary>
        /// 可用开始时间
        /// </summary>
        public string available_begin_time { get; set; }
        /// <summary>
        /// 可用结束时间
        /// </summary>
        public string available_end_time { get; set; }
        /// <summary>
        /// 是否单品优惠：true-是；false-否
        /// </summary>
        public bool singleitem { get; set; }
        /// <summary>
        /// 普通满减券面额、门槛信息
        /// </summary>
        public FixedValueStockMsg normal_coupon_information { get; set; }
        /// <summary>
        /// 已实扣代金券信息
        /// </summary>
        public CouponConsumeInfo consume_information { get; set; }

        /// <summary>
        /// 错误码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string messgae { get; set; }

    }
}