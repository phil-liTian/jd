using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 寄语类型 1|公共寄语 4|酒标寄语
    /// </summary>
    public enum WishesType
    {

        /// <summary>
        /// 公共寄语
        /// </summary>
        [Description("公共寄语")]
        Common = 1,

        /// <summary>
        /// 主题寄语
        /// </summary>
        [Description("主题寄语")]
        Title=2,

        /// <summary>
        /// 酒标寄语
        /// </summary>
        [Description("酒标寄语")]
        WineLabel = 4,

        /// <summary>
        /// 主题模板寄语
        /// </summary>
        [Description("主题模板寄语")]
        Template=5,
    }
}
