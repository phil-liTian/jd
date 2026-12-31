using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 团购类型
    /// </summary>
    public enum TuanType
    {
        /// <summary>
        /// 团购
        /// </summary>
        [Description("团购")]
        Common = 1,
        /// <summary>
        /// 拼团
        /// </summary>
        [Description("拼团")]
        Group = 2,
        /// <summary>
        /// 秒杀
        /// </summary>
        [Description("秒杀")]
        Flash = 3,
    }
}
