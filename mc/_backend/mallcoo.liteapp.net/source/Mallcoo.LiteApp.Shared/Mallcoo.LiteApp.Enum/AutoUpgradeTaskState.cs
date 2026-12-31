using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum AutoUpgradeTaskState
    {
        None = 0,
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
        /// 关闭
        /// </summary>
        [Description("关闭")]
        Close = 6,

        /// <summary>
        /// 取消，小程序数据在后边编辑后，就变成取消状态，退出自动更新流程
        /// </summary>
        [Description("取消")]
        Cancel = 7,
    }
}
