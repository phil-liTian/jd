using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 物流方式
    /// </summary>
    public enum ExpressType
    {
        /// <summary>
        /// 自提
        /// </summary>
        [Description("自提")]
        SelfPickUp = 0,

        /// <summary>
        /// 快递
        /// </summary>
        [Description("快递")]
        Express = 1,
    }

    /// <summary>
    /// 发货状态
    /// </summary>
    public enum ShipStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("--")]
        Unknow = 0,

        /// <summary>
        /// 未发货
        /// </summary>
        [Description("未发货")]
        NotShip = 1,

        /// <summary>
        /// 已发货
        /// </summary>
        [Description("已发货")]
        Shipped = 2
    }
}
