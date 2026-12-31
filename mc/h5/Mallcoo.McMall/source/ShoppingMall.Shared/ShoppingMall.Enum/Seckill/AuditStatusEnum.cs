using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 秒杀活动审核状态
    /// </summary>
    public enum AuditStatusEnum
    {

        /// <summary>
        /// 默认
        /// </summary>
        None=0,

        /// <summary>
        /// 待审核
        /// </summary>
        UnAudit=1,

        /// <summary>
        /// 审核通过
        /// </summary>
        Pass=2,

        /// <summary>
        /// 审核驳回
        /// </summary>
        Reject=99,
    }
}
