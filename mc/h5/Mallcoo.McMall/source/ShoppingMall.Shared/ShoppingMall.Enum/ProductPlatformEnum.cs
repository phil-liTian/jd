using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品所属平台
    /// </summary>
    public enum ProductPlatformEnum
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,

        /// <summary>
        /// 通联储值卡充值
        /// </summary>
        AllinPay = 1,

        /// <summary>
        /// 福禄商品
        /// </summary>
        Fulu=2,

        /// <summary>
        /// 猫酷券
        /// </summary>
        McCoupon=10,

        /// <summary>
        /// 西瓜券
        /// </summary>
        XGCoupon=11,

    }
}
