using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 猫酷众包-小票审核动作角色
    /// </summary>
    public enum RVApprovedActionRole
    {
        /// <summary>
        /// 商场审核介入
        /// </summary>
        [Description("介入")]
        MallApprovedIntervene=1,
        /// <summary>
        /// 众包指派审核
        /// </summary>
        [Description("指派")]
        AssignMallApproved = 2
    }
}
