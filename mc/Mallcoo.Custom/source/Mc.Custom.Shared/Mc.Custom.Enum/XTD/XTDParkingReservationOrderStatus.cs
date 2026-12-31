using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 预约VIP车位的状态
    /// </summary>
    public enum XTDParkingReservationOrderStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无效")]
        None = 0,
        /// <summary>
        /// 已预约
        /// </summary>
        [Description("预约成功")]
        Reservation = 1,
        /// <summary>
        /// 订单完成
        /// </summary>
        [Description("完成")]
        Success = 2,
        /// <summary>
        /// 订单关闭
        /// </summary>
        [Description("关闭")]
        Close = 3,
        /// <summary>
        /// 已入场
        /// </summary>
        [Description("场内停车")]
        Enter = 4,
        /// <summary>
        /// 订单超时
        /// </summary>
        [Description("超时")]
        Overtime =-1,
        /// <summary>
        /// 订单取消
        /// </summary>
        [Description("撤销")]
        Cancel =-2,
        /// <summary>
        /// 订单取消
        /// </summary>
        [Description("撤销(系统)")]
        AdminCancel =-3
    }
}
