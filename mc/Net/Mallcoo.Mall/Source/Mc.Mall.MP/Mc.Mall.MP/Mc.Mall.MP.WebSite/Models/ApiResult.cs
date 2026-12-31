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

    public class Customv3Result<T>
    {
        public T d { get; set; }

        public int m { get; set; }
        public string e { get; set; }
    }

    public class Customerv3Data
    {
        public int bizCode { get; set; }
        public string msg { get; set; }

        public bool data { get; set; }
    }

}