using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Tiktok
{
    /// <summary>
    /// 抖音订单结算方式
    /// </summary>
    public enum TiktokSettleTypeEnum
    {

        /// <summary>
        ///无意义
        /// </summary>
        None=0,

        /// <summary>
        /// 总部结算
        /// </summary>
        HeadQuarter=1,

        /// <summary>
        /// 区域结算
        /// </summary>
        Region=2,

        /// <summary>
        /// 分店结算
        /// </summary>
        Store=3,
    }
}
