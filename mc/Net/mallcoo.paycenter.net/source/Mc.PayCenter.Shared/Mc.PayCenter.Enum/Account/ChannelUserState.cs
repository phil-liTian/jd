using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 渠道用户身份状态
    /// </summary>
    public enum ChannelUserState
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 有效
        /// </summary>
        [Description("有效")]
        Effective = 1,

        /// <summary>
        /// 无效
        /// </summary>
        [Description("无效")]
        invalid = 2,
    }
}
