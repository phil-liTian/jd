using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账状态
    /// </summary>
    public enum SharingStatus
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 受理成功
        /// </summary>
        [Description("受理成功")]
        ACCEPTED = 1,

        /// <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")]
        PROCESSING = 2,

        /// <summary>
        /// 分账成功
        /// </summary>
        [Description("分账成功")]
        FINISHED = 3,

        /// <summary>
        /// 处理失败，已关单
        /// </summary>
        [Description("处理失败，已关单")]
        CLOSED = 4,

        /// <summary>
        /// 异常，订单结束，参照数据
        /// </summary>
        [Description("异常,已关单")]
        FAIL = 5,

    }
}
