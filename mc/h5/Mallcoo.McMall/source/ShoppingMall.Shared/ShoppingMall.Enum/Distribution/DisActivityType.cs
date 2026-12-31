using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 分销活动类型
    /// </summary>
    public enum DisActivityType
    {
        /// <summary>
        /// 未选择，默认情况下认为是商家端分销
        /// </summary>
        [Description("暂无")]
        None =0,
        /// <summary>
        ///商家端分销
        /// </summary>
        [Description("商家端分销")]
        MallOrShop = 1,
        /// <summary>
        /// 用户端分销
        /// </summary>
        [Description("用户端分销")]
        Client = 2,
    }
}
