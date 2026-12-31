using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    public enum AuthorizeState
    {
        /// <summary>
        /// none
        /// </summary>
        [Description("None")]
        None = 0,

        /// <summary>
        /// 未授权
        /// </summary>
        [Description("未授权")]
        UNAUTHORIZED = 1,

        /// <summary>
        /// 已授权
        /// </summary>
        [Description("已授权")]
        AUTHORIZED = 2,

        /// <summary>
        /// 已取消授权
        /// </summary>
        [Description("已取消授权")]
        DEAUTHORIZED = 3
    }
}
