using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 入库物流方式
    /// </summary>
    public enum WarehousingLogistics
    {
        /// <summary>
        /// 上门自提 | 0
        /// </summary>
        VisitPickUp = 0,

        /// <summary>
        /// 客户寄回 | 1
        /// </summary>
        CustomerSentBack = 1,
    }
}
