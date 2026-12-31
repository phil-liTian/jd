using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Exceptions
{
    /// <summary>
    /// 参数异常
    /// </summary>
    public class ParamErrorException : Exception
    {
        public ParamErrorException()
            : base()
        {

        }
        public override string Message => "参数异常";
    }
    /// <summary>
    /// 参数异常
    /// </summary>
    public class SignAuthException : Exception
    {
        public SignAuthException()
            : base()
        {

        }
        public override string Message => "签名验证失败";
    }

    public class OuterAPIAppNotFoundException : Exception
    {
        public OuterAPIAppNotFoundException()
            : base()
        {

        }
        public override string Message => "";
    }
    /// <summary>
    /// 签名验证异常
    /// </summary>
    public class OuterAPISignAuthException : Exception
    {
        public OuterAPISignAuthException()
            : base()
        {

        }
        public override string Message => "签名验证失败";
    }

    /// <summary>
    /// 参数异常
    /// </summary>
    public class OuterAPIParamException : Exception
    {
        public OuterAPIParamException()
            : base()
        {

        }
        public override string Message => "参数异常";
    }
}