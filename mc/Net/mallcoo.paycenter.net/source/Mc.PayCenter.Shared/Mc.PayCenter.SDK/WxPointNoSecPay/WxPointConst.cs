using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 微信支付分常量
    /// </summary>
    public struct WxPointConst
    {
        /// <summary>
        /// 代扣失败
        /// </summary>
        public const string PayFail = "PAY_FAIL";
        /// <summary>
        /// 代扣已受理
        /// </summary>
        public const string PayAccepted = "ACCEPT";
        /// <summary>
        /// 代扣成功
        /// </summary>
        public const string PaySuccess = "SUCCESS";
        /// <summary>
        /// 转入退款
        /// </summary>
        public const string PayRefund = "REFUND";
    }
}
