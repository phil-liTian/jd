using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Lease
{
    /// <summary>
    /// 期限类型
    /// </summary>
    public enum LeaseDateLimitType
    {
        /// <summary>
        /// 固定时段
        /// </summary>
        [Description("固定时段")]
        FixedTimeInterval=1,
        /// <summary>
        /// 租借后有效期内
        /// </summary>
        [Description("有效期")]
        EffectiveTime =2,
    }
}
