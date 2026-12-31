using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 所属方类别（查询用）
    /// </summary>
    public enum BlevelType : int
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 集团 | 1
        /// </summary>
        Group = 1,

        /// <summary>
        /// 商场 | 2
        /// </summary>
        Mall = 2,

        /// <summary>
        /// 集团分配至商场 | 3
        /// </summary>
        GroupToMall = 3,

        /// <summary>
        /// 商场 和 集团分配至商场 和 商户赠与商场 | 4
        /// </summary>
        Mall_GroupToMall_ShopToMall = 4,

        /// <summary>
        /// 商户 | 5
        /// </summary>
        Shop = 5,

        /// <summary>
        /// 商场 和 集团分配至商场 和 商户 | 6
        /// </summary>
        Mall_GroupToMall_Shop = 6,

        /// <summary>
        /// 商户 和 商户赠与商场 | 7
        /// </summary>
        Shop_And_ShopToMall = 7,

        /// <summary>
        /// 商户赠与商场
        /// </summary>
        ShopToMall = 8,
    }
}
