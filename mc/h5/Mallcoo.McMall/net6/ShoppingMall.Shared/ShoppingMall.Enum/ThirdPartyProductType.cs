using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 用于标记商品是猫酷商品，还是第三方商品
    /// </summary>
    public enum ProductSource3TP : int
    {
        /// <summary>
        /// 默认情况
        /// </summary>
        None = 0,
        /// <summary>
        /// 猫酷商品|1
        /// </summary>
        MallCoo = 1,

        /// <summary>
        /// JD商品 - 江湖|2
        /// </summary>
        JD = 2,

        /// <summary>
        /// JD商品 - 开普勒|3
        /// </summary>
        JDCPT = 3,

        /// <summary>
        /// 昂捷 | 4
        /// </summary>
        RMIS = 4,

        /// <summary>
        /// 享库存|5
        /// </summary>
        XKCUN = 5,

        /// <summary>
        /// JDVOP | 6
        /// </summary>
        JDVOP = 6,

        /// <summary>
        /// 京东国际 | 7
        /// </summary>
        JDInternational = 7,

        /// <summary>
        /// 京东全球购 | 8
        /// </summary>
        JDWorldwide = 8,

        /// <summary>
        /// 通联储值卡
        /// </summary>
        AllinPay=9,

        /// <summary>
        /// 福禄
        /// </summary>
        Fulu=10,

        /// <summary>
        /// 橙券
        /// </summary>
        ChengQuan=12,

        /// <summary>
        /// 京东菁选（京东plus）
        /// </summary>
        JDJingXuan=13,
    }
}
