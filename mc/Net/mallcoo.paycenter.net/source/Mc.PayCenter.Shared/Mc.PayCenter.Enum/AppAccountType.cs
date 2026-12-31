using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 应用账号类型
    /// </summary>
    public enum AppAccountType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 标准
        /// </summary>
        [Description("标准")]
        Standard = 1,
        /// <summary>
        /// 定制
        /// </summary>
        [Description("定制")]
        Custom = 2,
    }
}
