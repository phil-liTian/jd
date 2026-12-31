using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 线上发货状态
    /// </summary>
    public enum OnlineDeliveryStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None =0,

        /// <summary>
        /// 待揽件
        /// </summary>
        [Description("待揽件")]
        Pending=1001,

        /// <summary>
        /// 揽件成功
        /// </summary>
        [Description("揽件成功")]
        PickUpSuccess = 1002,

        /// <summary>
        /// 揽件失败
        /// </summary>
        [Description("揽件失败")]
        PickUpFail = 1003,

        /// <summary>
        /// 揽件阶段-分配业务员
        /// </summary>
        [Description("分配业务员")]
        AllocationStaff = 1004,

        /// <summary>
        /// 运输阶段-更新运输轨迹
        /// </summary>
        [Description("更新运输轨迹")]
        LogisticsTrack =2001,

        /// <summary>
        /// 派送阶段-开始派送
        /// </summary>
        [Description("开始派送")]
        Dispatch = 3001,

        /// <summary>
        /// 派送阶段-签收成功
        /// </summary>
        [Description("签收成功")]
        ReceivedSuccess= 3002,

        /// <summary>
        /// 派送阶段-签收失败
        /// </summary>
        [Description("签收失败")]
        ReceivedFail= 3003,

        /// <summary>
        /// 异常阶段-订单滞留
        /// </summary>
        [Description("运单滞留")]
        Detain = 9001,

        /// <summary>
        /// 异常阶段-订单取消
        /// </summary>
        [Description("运单取消")]
        Cancel =9998,

        /// <summary>
        /// 订单手动取消
        /// </summary>
        [Description("运单取消")]
        HandCancel =9999,
    }
}
