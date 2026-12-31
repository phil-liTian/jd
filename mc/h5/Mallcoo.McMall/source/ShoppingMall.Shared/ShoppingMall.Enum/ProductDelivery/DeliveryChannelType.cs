using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品投放渠道类型
    /// </summary>
    public enum DeliveryChannelType
    {
        /// <summary>
        /// 抖音小程序
        /// </summary>
        [Description("抖音小程序")]
        TiktokApplet = 24,
    }
}
