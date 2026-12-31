using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 分页类别（无页码）
    /// </summary>
    public enum PageType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 首页 | 1
        /// </summary>
        HomePage = 1,

        /// <summary>
        /// 上一页 | 2
        /// </summary>
        PrevPage = 2,

        /// <summary>
        /// 下一页 | 3
        /// </summary>
        NextPage = 3,

        /// <summary>
        /// 尾页 | 4
        /// </summary>
        EndPage = 4
    }
}
