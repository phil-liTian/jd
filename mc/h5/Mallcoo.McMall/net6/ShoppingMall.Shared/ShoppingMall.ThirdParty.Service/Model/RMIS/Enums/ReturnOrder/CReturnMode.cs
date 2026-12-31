using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 寄回方式
    /// </summary>
    public enum CReturnMode
    {
        /// <summary>
        /// 快递
        /// </summary>
        Express = -1,

        /// <summary>
        /// EMS | 0
        /// </summary>
        EMS = 0,

        /// <summary>
        /// 客户自提
        /// </summary>
        VisitPickUp = 1,
    }
}
