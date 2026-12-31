using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.Code
{
    /// <summary>
    /// 营业状态
    /// </summary>
    public enum ShopOperatingStatus
    {
        /// <summary>
        /// 营业中|1
        /// </summary>
        Open = 1,

        /// <summary>
        /// 停止营业|2
        /// </summary>
        Close = 2,

        /// <summary>
        /// 装修中|3
        /// </summary>
        Decorating = 3,

        /// <summary>
        /// 即将开业|4
        /// </summary>
        OpenSoon = 4
    }
}
