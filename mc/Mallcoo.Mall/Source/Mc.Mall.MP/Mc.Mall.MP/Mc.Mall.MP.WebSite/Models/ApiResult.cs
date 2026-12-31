using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    public class ApiResult<T>
    {
        public T Data { get; set; }

        public int Code { get; set; }
        public string Message { get; set; }

        public Exception Exception { get; set; }
    }
}