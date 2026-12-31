using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// AI识别服务类别
    /// </summary>
    public enum DiscernServiceType:int
    {
        /// <summary>
        /// 仅调用第三方AI服务
        /// </summary>
        [Description("仅调用第三方AI服务")]
        ThirdPartAI = 1,
        /// <summary>
        /// 自研AI识别关联调用
        /// </summary>
        [Description("自研AI识别关联调用")]
        ThirdPartAndSelfDevelopAI = 2,
        /// <summary>
        /// 仅调用自研AI识别
        /// </summary>
        [Description("仅调用自研AI识别")]
        SelfDevelopAI = 3,
    }
}
