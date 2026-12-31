using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 第三方退单处理状态
    /// </summary>
    public enum OrderRefundTaskStatus : int
    {
        /// <summary>
        /// 未创建
        /// </summary>
        None=0,

        /// <summary>
        /// 已创建，未开始处理
        /// </summary>
        Created = 1,

        /// <summary>
        /// 处理中
        /// </summary>
        Processing = 2,

        /// <summary>
        /// 处理失败
        /// </summary>
        Failed = 3,

        /// <summary>
        /// 处理成功
        /// </summary>
        Completed = 4
    }
}
