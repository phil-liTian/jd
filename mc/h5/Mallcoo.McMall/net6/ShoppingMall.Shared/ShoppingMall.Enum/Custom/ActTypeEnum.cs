using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制活动类型
    /// </summary>
    public enum ActTypeEnum
    {
        /// <summary>
        /// 正常
        /// </summary>
        Normal=1,

        /// <summary>
        /// 创世版
        /// </summary>
        Creation=2,

        /// <summary>
        /// 品鉴酒
        /// </summary>
        TasteWine=3,

        /// <summary>
        /// 品鉴箱 押金
        /// </summary>
        TastWineBoxDeposit = 4,

        /// <summary>
        /// 品鉴箱 标准
        /// </summary>
        TastWineBox =5,
    }
}
