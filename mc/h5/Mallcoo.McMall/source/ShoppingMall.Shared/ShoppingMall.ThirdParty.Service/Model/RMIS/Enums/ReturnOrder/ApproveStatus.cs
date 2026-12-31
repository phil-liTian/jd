using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 退货单审批状态
    /// </summary>
    public enum ApproveStatus
    {
        /// <summary>
        /// 未审批 | 0
        /// </summary>
        UnApproval = 0,

        /// <summary>
        /// 审批通过 | 1
        /// </summary>
        ApprovalSuccess = 1,

        /// <summary>
        /// 审批未通过 | 2
        /// </summary>
        ApprovalFail = 2,
    }
}
