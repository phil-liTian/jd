using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 微信支付分免密支付基础返回参数
    /// </summary>
    public class WxPointNoSecPayResultBase
    {
        /// <summary>
        /// 错误码	
        /// </summary>
        [HttpParam("code")]
        public string code { get; set; }
        /// <summary>
        /// 错误提示
        /// </summary>
        [HttpParam("message")]
        public string message { get; set; }


        public bool IsSuccess
        {
            get
            {
                return string.IsNullOrEmpty(code);
            }
        }
    }
}
