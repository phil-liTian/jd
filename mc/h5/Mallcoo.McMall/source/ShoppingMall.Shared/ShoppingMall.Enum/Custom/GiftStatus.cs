using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制酒转赠状态
    /// </summary>
    public enum GiftStatus
    {
        /// <summary>
        /// 转赠中
        /// </summary>
        [Description("转赠中")]
        Request =1,

        /// <summary>
        /// 已接收
        /// </summary>
        [Description("已转赠")]
        Received =2,

        /// <summary>
        /// 取消
        /// </summary>
        [Description("取消")]
        Canceled =99,
    }
}
