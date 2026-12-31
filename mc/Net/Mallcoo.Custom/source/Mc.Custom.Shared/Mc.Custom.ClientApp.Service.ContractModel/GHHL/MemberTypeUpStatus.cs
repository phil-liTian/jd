using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Custom.ClientApp.Service.ContractModel.GHHL
{
    /// <summary>
    /// 卡等级升级状态,1:通过审核,2:审核中,0:待审核,-1:驳回,-2:失败
    /// </summary>
    public enum MemberTypeUpStatus
    {
        /// <summary>
        /// 审核中
        /// </summary>
        Approving = 2,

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
        Reject = -1,

        /// <summary>
        /// 失败
        /// </summary>
        Fail = -2
    }
}
