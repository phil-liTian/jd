using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 订单类型
    /// </summary>
    public enum OrderType
    {
        /// <summary>
        /// 未标注|0
        /// </summary>
        [Description("未标注")]
        None = 0,

        /// <summary>
        /// 普通订单|1
        /// </summary>
        [Description("普通订单")]
        Common = 1,

        /// <summary>
        /// 拼团订单|2
        /// </summary>
        [Description("拼团订单")]
        Group = 2,

        /// <summary>
        /// 外卖订单|3
        /// </summary>
        [Description("外卖订单")]
        TakeOut=3,

        /// <summary>
        /// 抖音码|4
        /// </summary>
        [Description("抖音码")]
        TiktokCode=4,

        /// <summary>
        /// 定制单
        /// </summary>
        [Description("酉无忌私定单")]
        Custom=99,

        /// <summary>
        /// 酉无忌创世版私定单
        /// </summary>
        [Description("酉无忌创世版私定单")]
        CustomCreation=100,

        /// <summary>
        /// 酉无忌品鉴酒
        /// </summary>
        [Description("酉无忌品鉴酒")]
        CustomTasteWine=110,

        /// <summary>
        /// 酉无忌品鉴箱（押金）
        /// </summary>
        [Description("酉无忌品鉴箱（押金）")]
        CustomTastWineBoxDeposit= 111,

        /// <summary>
        /// 酉无忌品鉴箱（标准）
        /// </summary>
        [Description("酉无忌品鉴箱（标准）")]
        CustomTastWineBox=112,
    }
}
