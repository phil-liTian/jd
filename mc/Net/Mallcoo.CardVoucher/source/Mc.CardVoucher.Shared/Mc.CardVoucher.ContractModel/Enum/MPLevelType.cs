using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 后台层级（内部业务流转用）
    /// </summary>
    public enum MPLevelType : int
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 集团层 | 1
        /// </summary>
        Group = 1,

        /// <summary>
        /// 商场层 | 2
        /// </summary>
        Mall = 2,

        /// <summary>
        /// 商家层 | 3
        /// </summary>
        Shop = 3,
    }
}
