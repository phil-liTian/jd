using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Inventory
{
    public enum CodeEnum
    {
        Error = 0,
        Success = 1,

        /// <summary>
        /// 提交销售单为空
        /// </summary>
        SalesIsNull = 900,

        #region kechuan

        /// <summary>
        /// 第三方接口异常
        /// </summary>
        ThridInterfaceError = 1001,

        /// <summary>
        /// 第三方接口未成功
        /// </summary>
        ThridInterfaceNotSuccess = 1002,

        /// <summary>
        /// 库存不足
        /// </summary>
        StoreIsNotEnough = 1003

        #endregion
    }
}
