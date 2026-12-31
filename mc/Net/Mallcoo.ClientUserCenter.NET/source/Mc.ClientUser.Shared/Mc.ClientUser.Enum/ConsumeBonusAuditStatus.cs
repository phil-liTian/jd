using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 消费积分审计状态
    /// </summary>
    public enum ConsumeBonusAuditStatus
    {
        /// <summary>
        /// 待审计
        /// </summary>
        WaitAudit=0,
        /// <summary>
        /// 审计通过
        /// </summary>
        Audited=1
    }
}
