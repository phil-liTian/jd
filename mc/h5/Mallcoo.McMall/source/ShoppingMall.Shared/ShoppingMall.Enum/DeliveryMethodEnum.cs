using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 物流发货方式
    /// </summary>
    public enum DeliveryMethodEnum
    {
        /// <summary>
        /// 线下发货方式（猫酷常规发货）
        /// </summary>
        Normal=0,

        /// <summary>
        /// 线上微信物流助手
        /// </summary>
        Online_WxMini=1,
    }
}
