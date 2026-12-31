using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    public enum PrintType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 邮寄单 | 1
        /// </summary>
        Mail = 1,

        /// <summary>
        /// 寄存单 | 2
        /// </summary>
        Deposit = 2,

        /// <summary>
        /// 移库单 | 3
        /// </summary>
        Move = 3,

        /// <summary>
        /// 出库单 | 4
        /// </summary>
        Out = 4,

        /// <summary>
        /// 酒标 | 5
        /// </summary>
        Lable = 5,

        /// <summary>
        /// 快递面单 | 6
        /// </summary>
        Express = 6,

        /// <summary>
        /// 标签 | 7
        /// </summary>
        Tag = 7,

        /// <summary>
        /// JD快递面单 | 8
        /// </summary>
        JDExpress = 8,

        /// <summary>
        /// 预打印酒标 | 9
        /// </summary>
        ReserveLable = 9,
    }
}
