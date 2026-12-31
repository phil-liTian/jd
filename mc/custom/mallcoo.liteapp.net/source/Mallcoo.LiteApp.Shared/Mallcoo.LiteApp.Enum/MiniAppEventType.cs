using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum MiniAppEventType
    {
        [Description("新增")]
        Add = 1,
        [Description("编辑")]
        Edit,
        [Description("提交代码")]
        SubmitCode,
        [Description("提交审核")]
        SumbitAudit,
        [Description("审核通过")]
        AuditPass,
        [Description("审核不通过")]
        AuditFailed,
        [Description("审核撤销")]
        AuditRevocation,
        [Description("一键升级")]
        OnClickUpgrade,
        [Description("回退")]
        VersionRollback,
        [Description("发布")]
        Release,
        [Description("修改可见性")]
        ModifyingVisibility,
        [Description("修改模板可跳转性")]
        ModifyingJumpAttribute,
        [Description("系统自动升级")]
        SystemAutoUpgrade,
        [Description("提交构建")]
        SubmitBuild,
        [Description("构建成功")]
        BuildSuccess,
        [Description("构建失败")]
        BuildFail,
        [Description("提交体验码成功")]
        SubmitExpSuccess,
        [Description("退回开发成功")]
        AuditedCancelSuccess,
        [Description("隐私接口申请")]
        PrivateInterfaceApply,

    }
}
