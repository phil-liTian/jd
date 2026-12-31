using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Distribution
{
    /// <summary>
    /// 分销员绑定类别
    /// </summary>
    public enum DistributionBindingType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 永久绑定
        /// </summary>
        Forever = 1,

        /// <summary>
        /// 不绑定
        /// </summary>
        NoBinding = 2,
    }
}
