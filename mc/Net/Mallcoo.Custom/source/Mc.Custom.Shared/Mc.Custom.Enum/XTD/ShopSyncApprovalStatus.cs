using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 商户同步审核状态
    /// </summary>
    public enum ShopSyncApprovalStatus
    {
        /// <summary>
        /// 通过审核
        /// </summary>
        Approved = 1,

        /// <summary>
        /// 待审核
        /// </summary>
        WaitApprove = 0,

        /// <summary>
        /// 驳回
        /// </summary>
        Reject = -1
    }
}
