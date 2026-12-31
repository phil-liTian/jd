using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.OpenAPI
{
    public class OpenAPIResponse : OpenAPIResponse<object>
    {

    }
    public class OpenAPIResponse<T>
    {
        public int Code { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
    }
}