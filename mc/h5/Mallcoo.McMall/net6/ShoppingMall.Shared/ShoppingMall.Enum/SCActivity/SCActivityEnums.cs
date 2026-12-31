using System.ComponentModel;

namespace ShoppingMall.Enum.SCActivity
{
    /// <summary>
    /// 补差优惠项目
    /// </summary>
    public enum RefType
    {
        None=0,
       /// <summary>
       /// 优惠券 | 1
       /// </summary>
        DiscountCoupon = 1,

        /// <summary>
        ///秒杀 | 2
        /// </summary>
        SecKill = 2,

        /// <summary>
        ///满减 | 3
        /// </summary>
        MoneyOff = 3,

        /// <summary>
        /// 拼团 | 4 
        /// </summary>
        Group=4,

        /// <summary>
        /// 勋章 | 5
        /// </summary>
        Medal=5,

        /// <summary>
        /// 积分抵现 | 6
        /// </summary>
        PointsCash=6,

        /// <summary>
        /// 会员权益
        /// </summary>
        Member=7,
    }

    /// <summary>
    /// 补差比例类型
    /// </summary>
    public enum SCRateType
    {
        None = 0,
        /// <summary>
        /// 按商场统一补差比例 | 1
        /// </summary>
        ByMall = 1,

        /// <summary>
        ///按商户分别设置比例 | 2
        /// </summary>
        ByShop = 2,

        /// <summary>
        /// 按商品规格分别设置比例 | 3
        /// </summary>
        BySku=3,

        /// <summary>
        /// 按商户或商品规格分别设置比例 | 4
        /// </summary>
        ByShopAndSku = 4,
    }
}
