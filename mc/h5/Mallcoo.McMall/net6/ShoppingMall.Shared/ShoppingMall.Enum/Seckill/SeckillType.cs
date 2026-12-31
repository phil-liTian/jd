using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 秒杀活动类型
    /// </summary>
    public enum SeckillType
    {
        /// <summary>
        /// 按固定时段（老版本逻辑） 限时秒杀
        /// </summary>
        [Description("按固定时段")]
        TimePeriod = 1,

        /// <summary>
        /// 按有效期（二期新版本逻辑）普通秒杀
        /// </summary>
        [Description("按有效期")]
        ValidityPeriod = 2
    }
}
