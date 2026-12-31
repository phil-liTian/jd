using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 商品类型
    /// </summary>
    public enum GoodsType
    {
        /// <summary>
        /// 没有意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 实物
        /// </summary>
        [Description("实物")]
        Object = 1,

        /// <summary>
        /// 虚拟
        /// </summary>
        [Description("虚拟")]
        Fictitious = 2,
    }
}
