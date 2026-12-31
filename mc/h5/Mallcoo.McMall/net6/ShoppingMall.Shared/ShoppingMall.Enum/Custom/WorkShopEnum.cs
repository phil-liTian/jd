using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 生成车间枚举
    /// </summary>
    public enum WorkShopEnum
    {
        /// <summary>
        /// 吉首
        /// </summary>
        [Description("吉首")]
        JiShou = 1001,

        /// <summary>
        /// 长沙
        /// </summary>
        [Description("吉首2")]
        ChangSha = 1010,
    }
}
