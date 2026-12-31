using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 酒窖状态
    /// </summary>
    public enum CellarStatus
    {


        /// <summary>
        /// 待定制
        /// </summary>
        [Description("待定制")]
        UnCustom = 1,

        /// <summary>
        /// 定制中
        /// </summary>
        [Description("定制中")]
        Customing = 4,

        /// <summary>
        /// 未寄存
        /// </summary>
        [Description("未储存")]
        UnDeposit = 10,

        /// <summary>
        /// 储存中
        /// </summary>
        [Description("储存中")]
        Depositing = 20,

        /// <summary>
        /// 待发货
        /// </summary>
        [Description("部分待发货")]
        UnSendPart = 30,

        /// <summary>
        /// 待发货
        /// </summary>
        [Description("待发货")]
        UnSend = 50,

        /// <summary>
        /// 已发货
        /// </summary>
        [Description("已发货")]
        Send = 60,

        /// <summary>
        /// 转库中
        /// </summary>
        [Description("转库中")]
        Transfer = 80,

        /// <summary>
        /// 转赠中
        /// </summary>
        [Description("转赠中")]
        Gifting = 100,

        /// <summary>
        /// 已转赠
        /// </summary>
        [Description("已转赠")]
        Gifted = 110,

        /// <summary>
        /// 已转库
        /// </summary>
        [Description("已转库")]
        Transfered = 120,

        /// <summary>
        /// 已过期(仅前端展示)
        /// </summary>
        [Description("已过期")]
        Expire = 190,

        /// <summary>
        /// 已失效 平台回收
        /// </summary>
        [Description("已回收")]
        Invalid = 199,

    }
}
