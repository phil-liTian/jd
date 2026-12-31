using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Lease
{
    public enum LeaseOrderStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无效")]
        None = 0,
        /// <summary>
        /// 订单完成
        /// </summary>
        [Description("交易完成")]
        Success = 1,
        /// <summary>
        /// 订单关闭
        /// </summary>
        [Description("交易关闭")]
        Close = 2,
        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFailed = 3,
        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 4,
        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        WaitPay = 5,
        /// <summary>
        /// 已预约
        /// </summary>
        [Description("已预约")]
        Reservation = 6,
        /// <summary>
        /// 待出借
        /// </summary>
        [Description("已支付待出借")]
        WaitLend = 7,
        /// <summary>
        /// 待归还
        /// </summary>
        [Description("待归还")]
        WaitRemand = 8,
        /// <summary>
        /// 待归还（已超时）
        /// </summary>
        [Description("待归还（已超时）")]
        TimeOutWaitRemand =9,
        /// <summary>
        /// 遗失
        /// </summary>
        [Description("遗失")]
        Loss =10,
        /// <summary>
        /// 已归还，待支付使用费
        /// </summary>
        [Description("已归还，待支付使用费")]
        WaitUFPay = 11  //20230831增加已归还待支付

    }
}
