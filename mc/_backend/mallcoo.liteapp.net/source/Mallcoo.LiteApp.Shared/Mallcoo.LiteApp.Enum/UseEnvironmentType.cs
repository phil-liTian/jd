using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 使用环境
    /// </summary>
    public enum UseEnvironmentType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// H5环境
        /// </summary>
        [Description("使用h5环境")]
        H5 = 1,

        /// <summary>
        /// 使用小程序环境
        /// </summary>
        [Description("使用小程序环境")]
        MiniApp = 2
    }
}
