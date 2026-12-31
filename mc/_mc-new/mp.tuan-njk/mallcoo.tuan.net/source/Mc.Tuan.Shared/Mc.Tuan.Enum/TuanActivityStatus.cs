using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 营销活动状态
    /// </summary>
    public enum TuanActivityStatus
    {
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
    /// <summary>
    /// 
    /// </summary>
    public enum TuanActivityRuleStatus
    {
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
