using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 审核状态
    /// </summary>
    public enum ApplyState
    {
        /// <summary>
        /// 驳回
        /// </summary>
        Reject=1,
        /// <summary>
        /// 运营已审核（通过）
        /// </summary>
        Pass = 2,
        /// <summary>
        /// 待审核(销管审核中)
        /// </summary>
        UnReview=3,
        /// <summary>
        /// 销管已审核（项目审核中）
        /// </summary>
        SaleManagerReviewed = 4,
        /// <summary>
        /// 项目已审核（运营审核中）
        /// </summary>
        ProjectReviewed = 5,
   
    }
}
