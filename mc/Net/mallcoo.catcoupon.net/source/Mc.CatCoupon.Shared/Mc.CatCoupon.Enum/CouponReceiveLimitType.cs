using System.ComponentModel;

namespace Mc.CatCoupon.Enum
{

    [Description("卡券领取限制类型")]
    public enum CouponReceiveLimitType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,


        /// <summary>
        /// 会员即可领取
        /// </summary>
        [Description("会员即可领取")]
        Member = 1,

        /// <summary>
        /// 限会员卡级领取
        /// </summary>
        [Description("限会员卡级领取")]
        AppointMemberLevel = 2,
    }
}
