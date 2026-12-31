using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Exceptions
{
    /// <summary>
    /// 提交参数验证失败错误
    /// </summary>
    public class ValidException : Exception
    {
        public ValidException() : base() { }

        public ValidException(string message) : base(message) { }

        public ValidException(string format, params object[] args) : base(string.Format(format, args))
        {

        }
    }
}