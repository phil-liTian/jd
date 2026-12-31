using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.PlatformAccount
{
    public enum AppIdConfigStatus
    {
        [Description("空")]
        None = 0,
        /// <summary>
        /// 删除|-1
        /// </summary>
        [Description("删除")]
        Deleted = -1,
        /// <summary>
        /// 正常或启用|1
        /// </summary>
        [Description("启用")]
        Normal = 1,
    }
}
