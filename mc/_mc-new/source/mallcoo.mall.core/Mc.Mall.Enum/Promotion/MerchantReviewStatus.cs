using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 商户审核状态
    /// </summary>
    public enum MerchantReviewStatus:int
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None = 0,

        /// <summary>
        /// 暂存
        /// </summary>
        [Description("暂存")]
        Staging = 1,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        UnAudited = 2,

        /// <summary>
        /// 审核驳回
        /// </summary>
        [Description("审核驳回")]
        AuditReject = 5,

        /// <summary>
        /// 已上线
        /// </summary>
        [Description("已上线")]
        OnLine = 10,

        /// <summary>
        /// 已下线
        /// </summary>
        [Description("已下线")]
        OffLine = 15,





    }
}
