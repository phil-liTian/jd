using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 券核销类型
    /// </summary>
    [Description("券核销类型")]
    public enum CouponVerificationType
    {
        /// <summary>
        /// 商场核销
        /// </summary>
        MallVerification = 2,
        /// <summary>
        /// 商户核销
        /// </summary>
        ShopVerification = 3
    }
}
