using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 分销员类型
    /// </summary>
    public enum DistributerType
    {
        /// <summary>
        /// 商场
        /// </summary>
        [Description("商场")]
        Mall = 1,

        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop = 2,

        /// <summary>
        /// 用户
        /// </summary>
        [Description("用户")]
        User = 3
    }
}
