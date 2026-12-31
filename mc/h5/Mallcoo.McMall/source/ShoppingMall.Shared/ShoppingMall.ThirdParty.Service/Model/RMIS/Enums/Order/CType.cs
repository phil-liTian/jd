using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 下单方式
    /// </summary>
    public enum CType
    {
        /// <summary>
        /// 前台订单
        /// </summary>
        front,
        /// <summary>
        /// 手机订单
        /// </summary>
        phone,
        /// <summary>
        /// 后台订单
        /// </summary>
        backend,
        /// <summary>
        /// 线上订单
        /// </summary>
        online,
    }
}
