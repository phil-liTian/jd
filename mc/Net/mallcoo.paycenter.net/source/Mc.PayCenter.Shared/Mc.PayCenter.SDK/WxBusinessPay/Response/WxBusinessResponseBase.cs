using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessPay.Response
{
    public class WxBusinessResponseBase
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
    }
}
