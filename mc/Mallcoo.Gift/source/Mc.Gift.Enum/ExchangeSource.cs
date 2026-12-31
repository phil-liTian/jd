using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 兑换来源
    /// </summary>
    public enum ExchangeSource
    {
        /// <summary>
        /// 用户端
        /// </summary>
        [Description("用户端")]
        UserClient = 1,

        /// <summary>
        /// 运营后台
        /// </summary>
        [Description("运营后台")]
        MpBackground = 2,
        /// <summary>
        /// 智能硬件
        /// </summary>
        [Description("智能硬件")]
        IntelligentHardware = 3,
    }
}
