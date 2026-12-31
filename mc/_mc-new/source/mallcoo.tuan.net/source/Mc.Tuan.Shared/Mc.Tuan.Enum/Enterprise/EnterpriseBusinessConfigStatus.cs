using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 
    /// </summary>
    public enum EnterpriseBusinessConfigStatus
    {
        /// <summary>
        /// 0-初始化 1-激活 2-未激活
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 已激活
        /// </summary>
        [Description("已激活")]
        Actived = 1,
        /// <summary>
        ///未激活
        /// </summary>
        [Description("未激活")]
        NotActive = 2,
    }
}
