using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 票据类型
    /// <remarks>code by LiangYi</remarks>
    /// </summary>
    public enum TicketType
    {
        None = -1,

        /// <summary>
        /// 纸质票
        /// </summary>
        PaperTicket = 0,

        /// <summary>
        /// 到店领取的电子票(本地电子票)
        /// </summary>
        ShopTicket = 1,

        /// <summary>
        /// 移动端领取的电子票(远程电子票)
        /// </summary>
        MobileTicket = 2,

        /// <summary>
        /// 由纸质票转化而来的电子票
        /// </summary>
        ConvertedTicket = 3,

        /// <summary>
        /// webApp端领取的电子票
        /// </summary>
        WebAppTicket = 4,

        /// <summary>
        /// 商场Kiosk领取的票
        /// </summary>
        KioskTicket = 5,
    }
}
