using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 订单类型
    /// </summary>
    public enum COrderType
    {
        /// <summary>
        /// 普通订单
        /// </summary>
        common,

        /// <summary>
        /// 抢购订单
        /// </summary>
        panic,

        /// <summary>
        /// 团购订单
        /// </summary>
        group,

        /// <summary>
        /// 提货券订单
        /// </summary>
        delVouchers,

        ///// <summary>
        ///// 虚拟订单（为C#关键字，暂时不要）
        ///// </summary>
        //virtual,
    }
}
