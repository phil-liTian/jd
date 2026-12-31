using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 插件申请状态
    /// </summary>
    public enum PluginApplyState
    {
        /// <summary>
        /// 未申请
        /// </summary>
        [Description("未申请")]
        NotApply = 0,

        /// <summary>
        /// 申请中
        /// </summary>
        [Description("申请中")]
        Applying = 1,

        /// <summary>
        /// 申请通过
        /// </summary>
        [Description("申请通过")]
        ApplyPass = 2,

        /// <summary>
        /// 被拒绝
        /// </summary>
        [Description("被拒绝")]
        ApplyRejected = 3,

        /// <summary>
        /// 申请已超时
        /// </summary>
        [Description("申请已超时")]
        ApplyTimeOut = 4,
    }
}
