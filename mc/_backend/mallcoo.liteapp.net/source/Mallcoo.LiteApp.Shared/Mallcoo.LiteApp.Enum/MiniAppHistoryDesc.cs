using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum MiniAppHistoryDesc
    {
        [Description("新增版本{0}")]
        Add = 1,
        [Description("编辑版本从{0}改变为{1}")]
        Edit,
        [Description("提交代码版本{0}")]
        SubmitCode,
        [Description("提交审核版本{0}")]
        SumbitAudit,
        [Description("审核通过版本{0}")]
        AuditPass,
        [Description("审核不通过版本{0}")]
        AuditFailed,
        [Description("审核撤销版本{0}")]
        AuditRevocation,
        [Description("一键升级版本从{0}到{1}")]
        OnClickUpgrade,
        [Description("回退版本从{0}到{1}")]
        VersionRollback,
        [Description("发布版本{0}")]
        Release,
        [Description("修改为可见版本{0}")]
        ModifyingVisible,
        [Description("修改为不可见版本{0}")]
        ModifyingInvisible,
        [Description("修改为模板可跳转小程序版本{0}")]
        ModifyingJumpAttribute,
        [Description("修改为模板不可跳转小程序版本{0}")]
        ModifyingUnJumpAttribute,
        [Description("系统自动升级版本从{0}到{1}")]
        SystemAutoUpgrade,
        [Description("系统版本{0}构建成功")]
        BuildSuccess,
        [Description("系统版本{0}提交构建")]
        SubmitBuild,
        [Description("系统版本{0}提交体验码成功")]
        SubmitExpSuccess,
        [Description("退回开发成功")]
        AuditedCancelSuccess,
    }
}
