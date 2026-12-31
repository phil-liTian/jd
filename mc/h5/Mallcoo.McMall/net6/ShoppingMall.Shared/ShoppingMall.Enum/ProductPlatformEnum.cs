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

        /// <summary>
        /// 橙券 话费
        /// </summary>
        ChengQuan_Tel = 12,

        /// <summary>
        /// 橙券 直充
        /// </summary>
        ChengQuan_Direct = 13,

        /// <summary>
        /// 京东plus会员 直充
        /// </summary>
        JDPlus_Direct = 14,



        /// <summary>
        /// 抖音码
        /// </summary>
        TiktokCode = 20,

    }
}
