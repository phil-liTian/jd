using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 商品定制 字体与颜色类型
    /// </summary>
    public enum ColorTypeEnum
    {
        /// <summary>
        /// 主标题
        /// </summary>
        [Description("主标题")]
        MainTitle = 1,

        /// <summary>
        /// 寄语
        /// </summary>
        [Description("寄语")]
        Wishes = 2,
    }
}
