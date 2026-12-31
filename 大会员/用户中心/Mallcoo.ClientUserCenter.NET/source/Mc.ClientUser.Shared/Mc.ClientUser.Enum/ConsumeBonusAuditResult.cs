using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 消费积分审计结果
    /// </summary>
    public enum ConsumeBonusAuditResult
    {
        /// <summary>
        /// 未通过
        /// </summary>
        [Description("未通过")]
        NoPass=1,
        /// <summary>
        /// 通过
        /// </summary>
        [Description("通过")]
        Pass =2
    }
}
