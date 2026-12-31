using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 
    /// </summary>
    public enum AppRangeType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 全部业务
        /// </summary>
        [Description("全部业务")]
        All = 1,
        /// <summary>
        /// 定制业务
        /// </summary>
        [Description("定制业务")]
        Specific = 2,
    }
}
