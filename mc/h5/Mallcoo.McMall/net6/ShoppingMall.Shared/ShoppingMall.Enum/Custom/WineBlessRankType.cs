using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 送祝福排行榜类型
    /// </summary>
    public enum WineBlessRankType
    {
        /// <summary>
        /// 普通用户
        /// </summary>
        [Description("普通用户")]
        NormalUser = 1,
        /// <summary>
        /// 分享官
        /// </summary>
        [Description("分享官")]
        Distributor = 2,
    }
}
