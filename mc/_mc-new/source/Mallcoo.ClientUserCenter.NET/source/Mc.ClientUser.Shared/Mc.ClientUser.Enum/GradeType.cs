using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 升降级类型
    /// </summary>
    public enum GradeType
    {
        /// <summary>
        /// 升级
        /// </summary>
        Upgrade=0,
        /// <summary>
        /// 降级
        /// </summary>
        Degrade=1,
        /// <summary>
        /// 手工调整
        /// </summary>
       // ManualAdjust=2
        /// <summary>
        /// 保级
        /// </summary>
        Grading = 2,

    }
}
