using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Exceptions
{
    public class MallPermissionException : System.Exception
    {
        public string Message { get; set; }
        public MallPermissionException(string message = null)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                message = "没有此权限";
            }
            Message = message;
        }
    }
}