using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.Common
{
    public enum NotifyType
    {
        /// <summary>
        /// None
        /// </summary>
        [Description("None")]
        None = 0,

        /// <summary>
        /// MQ
        /// </summary>
        [Description("MQ")]
        Mq = 1,

        /// <summary>
        /// Http请求
        /// </summary>
        [Description("Http请求")]
        Http = 2
    }
}
