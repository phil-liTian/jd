using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Community
{
    public enum CommunityContentStatus
    {
        /// <summary>
        /// 主理人删除
        /// </summary>
        [Description("主理人删除")]
        OwnerDel =-4,
        /// <summary>
        /// 后台删除
        /// </summary>
        [Description("后台删除")]
        AdminDel = -3,
        /// <summary>
        /// 用户自己删除
        /// </summary>
        [Description("用户自己删除")]
        UserDel =-2,
        /// <summary>
        /// 草稿
        /// </summary>
        [Description("草稿")]
        Draft =-1,
        /// <summary>
        /// 隐藏
        /// </summary>
        [Description("隐藏")]
        Hide =0,
        /// <summary>
        /// 显示
        /// </summary>
        [Description("显示")]
        Show = 1,
    }
    /// <summary>
    /// 审核状态
    /// </summary>
    public enum AuditStatus
    {

        /// <summary>
        /// 审核不通过 | -1
        /// </summary>
        [Description("审核不通过")]
        AuditNo = -1,
        /// <summary>
        /// 未审核 | 0
        /// </summary>
        [Description("未审核")]
        NotAudit = 0,

        /// <summary>
        /// 审核通过 | 1
        /// </summary>
        [Description("审核通过")]
        AuditYes = 1,
    }
}
