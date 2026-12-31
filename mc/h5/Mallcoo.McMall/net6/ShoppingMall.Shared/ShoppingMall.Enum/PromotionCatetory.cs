using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    ///优惠种类 -- 添加需要跟bi那边同步,最好上线前
    /// </summary>
    public enum PromotionCatetory : int
    {

        /// <summary>
        /// 会员优惠
        /// </summary>
        [Description("会员权益")]
        Member = 1,
        /// <summary>
        /// 秒杀
        /// </summary>
        [Description("秒杀")]
        Seckill = 100,
        /// <summary>
        /// 优惠券
        /// </summary>
        [Description("优惠券")]
        Promotion = 200,
        /// <summary>
        /// 满减
        /// </summary>
        [Description("满减")]
        MoneyOff = 300,
        /// <summary>
        /// 拼团
        /// </summary>
        [Description("拼团")]
        Group = 500,
        /// <summary>
        /// 勋章
        /// </summary>
        [Description("勋章")]
        Medal = 600,
        /// <summary>
        /// 分销推广
        /// </summary>
        [Description("推广")]
        Distribution = 700,

        /// <summary>
        /// 积分抵现
        /// </summary>
        [Description("积分抵现")]
        PointsCash = 900,
        /// <summary>
        /// 积分消耗（仅前端展示使用，即积分抵现 积分部分）
        /// </summary>
        [Description("积分消耗")]
        PointsCashForPoints = 901,

        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None = 999,

        /// <summary>
        /// 经销商自用提货
        /// </summary>
        [Description("经销商自用提货")]
        AgentNone = 1001,
        /// <summary>
        /// 经销商自用提货
        /// </summary>
        [Description("员工代下单")]
        StaffNone = 1002,

        //1000 表示积分抵扣 但不是一种优惠

        /// <summary>
        /// 抖音活动优惠
        /// </summary>
        [Description("抖音活动")]
        TiktokAcitvity = 2000,


        /// <summary>
        /// 会员优惠（新）
        /// </summary>
        [Description("会员优惠")]
        MemberPromoton = 2010,
    }
}
