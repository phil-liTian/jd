using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// ERP入库状态
    /// </summary>
    public enum WarehousingState
    {
        /// <summary>
        /// 已确认 | 0
        /// </summary>
        Confirm = 0,

        /// <summary>
        /// 已入库 | 1
        /// </summary>
        PutInStorage = 1,
    }
}
