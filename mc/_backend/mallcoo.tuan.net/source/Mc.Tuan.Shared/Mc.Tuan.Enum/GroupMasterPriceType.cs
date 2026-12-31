using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 拼主价类型
    /// </summary>
    public enum GroupMasterPriceType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        ///有拼主价
        /// </summary>
        [Description("是")]
        HasMasterPrice = 1,
        /// <summary>
        ///没有拼主价
        /// </summary>
        [Description("否")]
        NotHasMasterPrice = 2,
    }
}
