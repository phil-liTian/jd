using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 优惠类型
    /// </summary>
    public enum PromotionType : int
    {
        /// <summary>
        /// 会员等级折扣
        /// </summary>
        [Description("会员等级折扣")]
        Member = 1,
        /// <summary>
        /// 代金券
        /// </summary>
        [Description("代金券")]
        Vouchers = 2,
        /// <summary>
        /// 折扣券
        /// </summary>
        [Description("折扣券")]
        DiscountCoupon = 3,
        /// <summary>
        /// 秒杀
        /// </summary>
        [Description("秒杀")]
        Seckill = 4,
        /// <summary>
        /// 满额立减
        /// </summary>
        [Description("满额立减")]
        FullMoney = 20,
        /// <summary>
        /// 满件立减
        /// </summary>
        [Description("满件立减")]
        FullQuantity = 21,
        /// <summary>
        /// 拼团
        /// </summary>
        [Description("拼团")]
        Group = 30,

        /// <summary>
        /// 勋章
        /// </summary>
        [Description("勋章")]
        Medal=40,

        /// <summary>
        /// 商品积分抵现，指用户主动使用积分
        /// </summary>
        [Description("商品积分抵现")]
        ProductBonus=50,
        /// <summary>
        /// 服务费积分抵现
        /// </summary>
        [Description("服务费积分抵现")]
        ServiceBonus = 51,

        /// <summary>
        /// 抖音活动优惠
        /// </summary>
        [Description("抖音活动优惠")]
        TiktokAcitvityDiscount=80,

    }
}
