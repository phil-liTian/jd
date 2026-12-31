using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models
{
    public class TestRequest : RequestModel
    {
        public string Text { get; set; }
    }
    public class TestResponse : ResponseModelWithMessage
    {
        public string Text { get; set; }
    }
}