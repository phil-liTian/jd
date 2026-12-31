using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    public enum FoundGroupWayType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 系统自动成团
        /// </summary>
        [Description("系统自动成团")]
        SystemAuto = 1,
        /// <summary>
        /// 主动参与
        /// </summary>
        [Description("主动参与")]
        ActiveJoin = 2,
    }
}
