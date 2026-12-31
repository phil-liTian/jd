using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 参与次数限制类型
    /// </summary>
    [Description("参与次数限制类型")]
    public enum JoinCountLimitType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 无参与次数限制
        /// </summary>
        [Description("无参与次数限制")]
        Infinite = 1,

        /// <summary>
        /// 每日参与次数限制
        /// </summary>
        [Description("每日参与次数限制")]
        Everyday = 2,

        /// <summary>
        /// 活动期间参与次数限制
        /// </summary>
        [Description("活动期间参与次数限制")]
        Activity = 3,
    }
}
