using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 订单处理状态
    /// </summary>
    public enum OrderProcessState : int
    {
        /// <summary>
        /// 处理中
        /// </summary>
        Processing = 1,

        /// <summary>
        /// 处理完成（只有处理完成的订单，才可被其他服务处理）
        /// </summary>
        Processed = 2,

        /// <summary>
        /// 未成功订单
        /// </summary>
        UnSucces = 4,

        /// <summary>
        /// 已成功订单
        /// </summary>
        Succes = 8,
    }
}
