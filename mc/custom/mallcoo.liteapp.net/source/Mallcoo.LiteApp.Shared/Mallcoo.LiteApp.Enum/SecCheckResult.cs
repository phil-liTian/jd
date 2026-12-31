using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 安全检查结果
    /// </summary>
    public enum SecCheckResult
    {
        /// <summary>
        /// 内容正常	|0
        /// </summary>
        [Description("内容正常")]
        Normal = 0,

        /// <summary>
        /// 内容含有违法违规内容|87014
        /// </summary>
        [Description("内容含有违法违规内容")]
        NotNormal = 87014,

    }
}
