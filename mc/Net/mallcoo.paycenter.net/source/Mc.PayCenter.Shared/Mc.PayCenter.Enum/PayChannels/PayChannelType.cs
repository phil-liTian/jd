using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.PayChannels
{
    /// <summary>
    /// 支付方式类型
    /// </summary>
    public enum PayChannelType
    {
        /// <summary>
        /// 公共
        /// </summary>
        [Description("公共")]
        Public=0,
        /// <summary>
        /// 商场特有
        /// </summary>
        [Description("商场特有")]
        Mall=1,
        /// <summary>
        /// 应用特有
        /// </summary>
        [Description("应用特有")]
        App=2,
    }
}
