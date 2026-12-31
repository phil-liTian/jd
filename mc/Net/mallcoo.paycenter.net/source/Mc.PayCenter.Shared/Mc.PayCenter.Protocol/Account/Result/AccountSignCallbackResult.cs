using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 账户签约回调
    /// </summary>
    public class AccountSignCallbackResult
    {
        /// <summary>
        /// 签约成功返回的内容
        /// </summary>
        public string SuccessContent { get; set; }

        /// <summary>
        /// 签约成功回调地址
        /// </summary>
        public string ReturnUrl { get; set; }
    }
}
