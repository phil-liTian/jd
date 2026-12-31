using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 订单处理状态
    /// </summary>
    public enum CProcessStatus
    {
        /// <summary>
        /// 未处理 | 0
        /// </summary>
        Untreated = 0,

        /// <summary>
        /// 已确认 | 1
        /// </summary>
        Confirmed = 1,

        /// <summary>
        /// 已出库 | 2
        /// </summary>
        HaveOutbound = 2,

        /// <summary>
        /// 已签收 | 3
        /// </summary>
        Received = 3,

        /// <summary>
        /// 已取消 | 4
        /// </summary>
        Canceled = 4,

        /// <summary>
        /// 已拒收 | 5
        /// </summary>
        HasBeenRejected = 5,

        /// <summary>
        /// 备货中 | 6
        /// </summary>
        InTheStock = 6,

        /// <summary>
        /// 已至自提点 | 7
        /// </summary>
        HasSelfPickupSite = 7,
    }
}
