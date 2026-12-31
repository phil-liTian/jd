using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 参团状态
    /// </summary>
    public enum OfferedGroupStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        None = 0,
        /// <summary>
        ///参团中
        /// </summary>
        Offering = 10,
        /// <summary>
        /// 参团成功
        /// </summary>
        OfferedSuccess = 20,
        /// <summary>
        ///参团失败
        /// </summary>
        OfferedFailed = 30,
    }
}
