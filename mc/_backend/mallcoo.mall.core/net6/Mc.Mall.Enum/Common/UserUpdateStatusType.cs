using System.ComponentModel;

namespace Mc.Mall.Enum
{
    public enum UserUpdateStatusType
    {
        /// <summary>
        /// 用户解冻或者冻结|0
        /// </summary>
        [Description("用户解冻或者冻结")]
        User = 0,

        /// <summary>
        /// 会员解冻或者冻结|1
        /// </summary>
        [Description("会员解冻或者冻结")]
        MallCard = 1,

        /// <summary>
        /// 商户解冻或者冻结|2
        /// </summary>
        [Description("商户解冻或者冻结")]
        Shop = 2,
    }
}