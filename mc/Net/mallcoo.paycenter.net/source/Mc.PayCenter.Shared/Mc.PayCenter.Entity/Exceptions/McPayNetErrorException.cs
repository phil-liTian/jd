using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Exceptions
{
    /// <summary>
    /// 相关调用网络异常
    /// </summary>
    public class McPayNetException : McPayException
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="response"></param>
        /// <param name="reason"></param>
        public McPayNetException(ResponseCode response, string reason = "") : base(response, reason)
        {

        }
    }
}
