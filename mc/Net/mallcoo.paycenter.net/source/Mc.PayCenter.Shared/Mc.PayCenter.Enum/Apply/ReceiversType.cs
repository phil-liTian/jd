using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账接收方类型
    /// </summary>
    public enum ReceiversType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        MERCHANT_ID = 1,
        /// <summary>
        /// 个人
        /// </summary>
        [Description("个人")]
        PERSONAL_OPENID = 2,
    }
}
