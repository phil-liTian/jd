using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 酒窖发货单状态
    /// </summary>
   public  enum CDeliveryStatus
    {
        /// <summary>
        /// 待出库
        /// </summary>
        [Description("待出库")]
        ToBeDelivered =15,

        /// <summary>
        /// 出库中
        /// </summary>
        [Description("出库中")]
        InDelivery=20,

        /// <summary>
        /// 待制标
        /// </summary>
        [Description("待制标")]
        MakeTag=25,

        /// <summary>
        /// 制标中
        /// </summary>
        [Description("制标中")]
        MakingTag =30,

        /// <summary>
        /// 待贴标
        /// </summary>
        [Description("待贴标")]
        PasteTag=35,

        /// <summary>
        /// 待装配
        /// </summary>
        [Description("待装配")]
        ToBeShipped=40,

        /// <summary>
        /// 待发货
        /// </summary>
        [Description("待发货")]
        SendGoods=45,

        /// <summary>
        /// 发货中
        /// </summary>
        [Description("发货中")]
        SendingGoods=50,

        /// <summary>
        /// 发货成功
        /// </summary>
        [Description("发货成功")]
        SendSuccess=55,

        /// <summary>
        /// 发货失败
        /// </summary>
        [Description("发货失败")]
        SendFail=60,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Complete=65,
    }
}
