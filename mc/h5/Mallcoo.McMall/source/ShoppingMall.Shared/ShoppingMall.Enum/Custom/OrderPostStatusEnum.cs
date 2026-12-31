using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 邮寄单状态
    /// </summary>
    public enum OrderPostStatusEnum
    {
        /// <summary>
        /// 待制标
        /// </summary>
        [Description("待制标")]
        MakeTag = 1,
        /// <summary>
        /// 制标中
        /// </summary>
        [Description("制标中")]
        MakingTag = 2,
        /// <summary>
        /// 待贴标
        /// </summary>
        [Description("待贴标")]
        PasteTag = 5,
        /// <summary>
        /// 待装配
        /// </summary>
        [Description("待装配")]
        ToBeShipped = 10,
        /// <summary>
        /// 待发货
        /// </summary>
        [Description("待发货")]
        SendGoods = 15,
        /// <summary>
        /// 发货中
        /// </summary>
        [Description("发货中")]
        SendingGoods = 16,
        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Complete = 20,
    }
}
