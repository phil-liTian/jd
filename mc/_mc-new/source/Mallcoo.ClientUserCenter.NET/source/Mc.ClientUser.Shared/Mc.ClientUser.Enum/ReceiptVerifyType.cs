using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 小票审核类型
    /// </summary>
    public enum ReceiptVerifyType
    {
        /// <summary>
        /// 审核(默认)
        /// </summary>
        [Description("初审")]
        Verify = 0,
        /// <summary>
        /// 复审
        /// </summary>
        [Description("复审")]
        ReVerify =1,
        /// <summary>
        /// 重审
        /// </summary>
        [Description("重审")]
        AgainVerify =2,
        /// <summary>
        /// 异常审核
        /// </summary>
        [Description("异常订单处理")]
        ErrorVerify =3
    }
}
