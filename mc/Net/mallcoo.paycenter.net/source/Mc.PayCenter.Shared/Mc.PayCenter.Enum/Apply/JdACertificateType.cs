using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 京东聚合支付进件证件类型
    /// </summary>
    public enum JdACertificateType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 身份证
        /// </summary>
        [Description("身份证")]
        IDENTIFICATION = 1,
        /// <summary>
        /// 护照
        /// </summary>
        [Description("护照")]
        PASSPORT = 2,
    }
}
