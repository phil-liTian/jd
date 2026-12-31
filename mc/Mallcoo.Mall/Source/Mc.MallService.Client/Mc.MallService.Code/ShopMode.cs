using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.Code
{
    /// <summary>
    /// 商户模式
    /// </summary>
    public enum ShopMode
    {
        /// <summary>
        /// 实体商户，在商场内的 | 1
        /// </summary>
        RealityShop = 1,

        /// <summary>
        /// 虚拟商户，属于商场体制外商户 | 2
        /// </summary>
        VisualShop = 2,

    }
}
