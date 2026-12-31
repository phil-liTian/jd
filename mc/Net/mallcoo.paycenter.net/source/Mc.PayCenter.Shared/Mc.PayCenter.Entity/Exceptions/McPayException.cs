using System;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity.Exceptions
{
    /// <summary>
    /// 猫酷支付中心异常
    /// </summary>
    public class McPayException : Exception
    {
        
        public McPayException(ResponseCode response, string reason = "")
        {
            Code = (int)response;
            if (!string.IsNullOrEmpty(reason))
                Msg = string.Format(response.Description(), reason);
            else
                Msg = response.Description();
        }

        public override string Message => Msg;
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
