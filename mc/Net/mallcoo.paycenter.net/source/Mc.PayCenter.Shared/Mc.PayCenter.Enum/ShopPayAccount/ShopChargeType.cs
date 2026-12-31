using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 商户手续费类型
    /// </summary>
    public enum ShopChargeType:int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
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
    }
}
