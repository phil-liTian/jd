using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 发布状态：未提交审核，审核中，审核通过，已发布，已回滚
    /// </summary>
    public enum ReleaseState
    {
        /// <summary>
        /// 默认
        /// </summary>
        [Description("默认")]
        none = 0,

        /// <summary>
        /// 未提交代码
        /// </summary>
        [Description("未提交代码")]
        NotSubmitExp = 1,

        /// <summary>
        /// 代码提交成功
        /// </summary>
        [Description("代码提交成功")]
        SubmitExpSuccess = 2,

        /// <summary>
        /// 提交微信审核中
        /// </summary>
        [Description("提交渠道审核中")]
        SubmitAudit = 3,

        /// <summary>
        /// 微信审核通过
        /// </summary>
        [Description("渠道审核通过")]
        AuditSuccess = 4,

        /// <summary>
        /// 已发布
        /// </summary>
        [Description("已发布")]
        Release = 5,

        /// <summary>
        /// 已回滚
        /// </summary>
        [Description("已回滚")]
        Revert = 6,

        [Description("构建提交审核中")]
        BuildSubmitSuccess = 7,

        /// <summary>
        /// 构建成功
        /// </summary>
        [Description("构建成功")]
        BuildSuccess = 8,

        [Description("提交体验版本中")]
        SubmitExping = 9,

        /// <summary>
        /// 未上线
        /// </summary>
        [Description("未上线")]
        Offline=10,

        /// <summary>
        /// 未上线
        /// </summary>
        [Description("已上线")]
        Online=11,


    }
}
