using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 功能入口的类型
    /// </summary>
    public enum GiftIconType
    {
        /// <summary>
        /// 链接|0
        /// </summary>
        [Description("链接")]
        Url = 0,
        /// <summary>
        /// 礼品|1
        /// </summary>
        [Description("礼品")]
        Gift=1,
    }
}
