using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Enum.QualificationDiscount
{
    /// <summary>
    /// 高级配置类型
    /// </summary>
    public enum AdvancedType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NULL = 0,

        /// <summary>
        /// 会员卡等级
        /// </summary>
        [Description("会员卡等级")]
        Member = 1,

        /// <summary>
        /// 付费会员
        /// </summary>
        [Description("付费会员")]
        PaidMember = 2,

        /// <summary>
        /// 勋章
        /// </summary>
        [Description("勋章")]
        Medal = 3,

        /// <summary>
        /// 消费
        /// </summary>
        [Description("消费")]
        Consumption = 4,

        /// <summary>
        /// 用户标签
        /// </summary>
        [Description("用户标签")]
        UserTag = 5,
    }
}
