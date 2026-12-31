using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Core
{
    /// <summary>
    /// 猫酷支付中心异常
    /// </summary>
    public class LiteappException : Exception
    {

        public LiteappException(LiteAppApiCode response, string reason = "")
        {
            Code = (int)response;
            if (!string.IsNullOrEmpty(reason))
            {
                Msg = string.Format(response.Description(), reason);
            }
            else
            {
                Msg = response.Description();
            }
        }
        /// <summary>
        /// 错误码
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 错误内容
        /// </summary>
        public string Msg { get; set; }
    }
}