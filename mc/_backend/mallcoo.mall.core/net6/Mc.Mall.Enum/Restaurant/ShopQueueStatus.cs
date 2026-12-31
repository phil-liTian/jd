using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 我们的排号状态（非第三方）
    /// </summary>
    public enum ShopQueueStatus
    {
        /// <summary>
        /// 正常可领号
        /// </summary>
        Normal=0,
        /// <summary>
        /// 线下取号
        /// </summary>
        OffLineQueue=1,
        /// <summary>
        /// 不用排队
        /// </summary>
        NoQueue=2,
        /// <summary>
        ///商户休息中
        /// </summary>
        ShopRest=3,
        /// <summary>
        /// 暂停取号
        /// </summary>
        StopQueue=4,
        /// <summary>
        /// 没联网
        /// </summary>
        OffLine=5

    }
}
