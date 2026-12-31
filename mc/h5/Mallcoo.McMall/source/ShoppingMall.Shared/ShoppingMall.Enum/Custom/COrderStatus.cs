using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制单状态
    /// </summary>
    public enum COrderStatus
    {

        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None=0,

        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        UnPay = 1,

        /// <summary>
        /// 待定制
        /// </summary>
        [Description("待定制")]
        UnCustom = 2,

        /// <summary>
        /// 拣货中
        /// </summary>
        [Description("拣货中")]
        PickUp = 3,

        /// <summary>
        /// 定制中
        /// </summary>
        [Description("定制中")]
        Customing = 4,

        /// <summary>
        ///  待发货
        /// </summary>
        [Description("待发货")]
        UnSend = 5,

        /// <summary>
        /// 待储存
        /// </summary>
        [Description("待储存")]
        UnDeposit = 6,

        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 7,

        /// <summary>
        /// 已全部退款
        /// </summary>
        [Description("已退款")]
        Refunded = 8,

        /// <summary>
        /// 已发货
        /// </summary>
        [Description("已发货")]
        Send = 10,


        /// <summary>
        /// 储存中
        /// </summary>
        [Description("储存中")]
        Deposit = 20,

        /// <summary>
        /// 已转赠(全部转赠)
        /// </summary>
        [Description("已转赠")]
        Gifted = 30,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Accomplished = 40,

        /// <summary>
        /// 售后中
        /// </summary>
        [Description("售后中")]
        SaleAftering = 55,

        /// <summary>
        /// 已全部售后
        /// </summary>
        [Description("已售后")]
        SaleAftered = 56,

        /// <summary>
        /// 用户取消
        /// </summary>
        [Description("已取消")]
        UserClose = 98,

        /// <summary>
        /// 系统自动已取消
        /// </summary>
        [Description("已取消")]
        SystemClose = 99,



    }
}
