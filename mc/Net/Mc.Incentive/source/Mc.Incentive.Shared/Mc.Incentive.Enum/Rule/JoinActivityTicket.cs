using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 参与活动小票
    /// </summary>
    [Description("规则层级类型")]
    public enum JoinActivityTicket : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 活动期间小票
        /// </summary>
        [Description("活动期间小票")]
        Ticket_ActivityPeriod = 1,

        /// <summary>
        /// 当日小票
        /// </summary>
        [Description("当日小票")]
        Ticket_CurrentDay = 2,
    }
}
