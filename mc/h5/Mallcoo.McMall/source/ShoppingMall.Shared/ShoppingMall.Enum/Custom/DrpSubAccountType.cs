using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 交易分账类型
    /// </summary>
    public enum DrpSubAccountType
    {
        /// <summary>
        /// 分销员
        /// </summary>
        Distributor=1,

        /// <summary>
        /// 上级分销员
        /// </summary>
        SuperiorDist=2,

        /// <summary>
        /// 平台
        /// </summary>
        Platform=3,
    }
}
