using ShoppingMall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Open.ExpressService.HostWeb.Common
{
    public class UserFriendlyException : Exception
    {
        public UserFriendlyException(string message)
            : base(message)
        {

        }
        public UserFriendlyException(CodeEnum errorCode, string message)
            : base(message)
        {
            this.ErrorCode = errorCode;
        }

        public UserFriendlyException(CodeEnum errorCode, string message, object data)
            : base(message)
        {
            this.ErrorCode = errorCode;
            ErrorBody = data;
        }

        public UserFriendlyException(Exception inner, CodeEnum errorCode, string message)
            : base(message, inner)
        {
            this.ErrorCode = errorCode;
        }

        public object ErrorBody { get; set; }


        public CodeEnum ErrorCode { get; set; }
    }
}