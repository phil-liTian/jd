using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Parking
{
    public enum ParkingReservationOrderStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无效")]
        None = 0,
        /// <summary>
        /// 订单完成
        /// </summary>
        [Description("完成")]
        Success = 1,
        /// <summary>
        /// 订单关闭
        /// </summary>
        [Description("关闭")]
        Close = 2,
        /// <summary>
        /// 已下单
        /// </summary>
        [Description("已下单")]
        NewCreate = 3,
        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFailed = 4,
        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 5,
        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        WaitPay = 6,
        /// <summary>
        /// 已预约
        /// </summary>
        [Description("已预约")]
        Reservation = 7,
        /// <summary>
        /// 延长预约待支付
        /// </summary>
        [Description("延长预约待支付")]
        RenewWaitPay = 8,
        /// <summary>
        /// 已延长
        /// </summary>
        [Description("已延长")]
        Renew = 9,
        ///// <summary>
        ///// 待入场
        ///// </summary>
        //[Description("待入场")]
        //WaitLend = 9,
        /// <summary>
        /// 已入场
        /// </summary>
        [Description("已入场")]
        Enter = 10,
        /// <summary>
        /// 取消中
        /// </summary>
        [Description("取消中")]
        Cancelling = 11,
        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Canceled = 12,
        /// <summary>
        /// 已离场
        /// </summary>
        [Description("已离场")]
        Leave = 13,
        /// <summary>
        /// 已取消(后台操作)
        /// </summary>
        [Description("已取消(后台操作)")]
        CanceledMP = 14,
        /// <summary>
        /// 已超时
        /// </summary>
        [Description("已超时")]
        TimeOut = 15,
    }
}
