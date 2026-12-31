using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 商品定制 尺寸类型
    /// </summary>
    public enum SizeTypeEnum
    {
        /// <summary>
        /// 酒瓶实际尺寸
        /// </summary>
        [Description("酒瓶实际尺寸")]
        Body=1,

        /// <summary>
        /// 酒标实际尺寸
        /// </summary>
        [Description("酒标尺寸配置")]
        Lable = 2,

        /// <summary>
        /// 主标题卡片尺寸配置
        /// </summary>
        [Description("主标题卡片尺寸配置")]
        TitleCard =3,

        /// <summary>
        /// 寄语卡片尺寸配置
        /// </summary>
        [Description("寄语卡片尺寸配置")]
        WishesCard = 4,
    }
}
