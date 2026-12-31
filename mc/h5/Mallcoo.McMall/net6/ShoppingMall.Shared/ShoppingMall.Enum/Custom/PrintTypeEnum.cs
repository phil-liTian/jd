using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 打印单类别枚举
    /// </summary>
    public enum PrintTypeEnum
    {
        /// <summary>
        /// 无意义
        /// </summary>
        None = 0,

        /// <summary>
        /// 邮寄单
        /// </summary>
        [Description("邮寄单")]
        Mail =1,

        /// <summary>
        /// 储存单
        /// </summary>
        [Description("储存单")]
        Deposit =2,

        /// <summary>
        /// 移库单
        /// </summary>
        [Description("移库单")]
        Move =3,

        /// <summary>
        /// 出库单
        /// </summary>
        [Description("出库单")]
        Out =4,

        /// <summary>
        /// 酒标
        /// </summary>
        [Description("酒标")]
        Lable=5,

        /// <summary>
        /// 快递面单
        /// </summary>
        [Description("快递面单")]
        Express=6,

        /// <summary>
        /// 标签
        /// </summary>
        [Description("标签")]
        Tag=7,

        /// <summary>
        /// JD快递面单
        /// </summary>
        [Description("JD快递面单")]
        JDExpress=8,

        /// <summary>
        /// 预打印酒标
        /// </summary>
        [Description("预打印酒标")]
        ReserveLable=9,
    }
}
