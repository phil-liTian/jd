using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.Tests.APITest.WebSite.Models
{
    public class ResponseModel
    {
        /// <summary>
        /// Request Header
        /// </summary>
        public string RequestHeader { get; set; }

        /// <summary>
        /// Response Header
        /// </summary>
        public string ResponseHeader { get; set; }

        /// <summary>
        /// ResponseBody
        /// </summary>
        public string ResponseBody { get; set; }

        /// <summary>
        /// 状态码数字
        /// </summary>
        public int StatusCodeInt { get; set; }

        /// <summary>
        /// 状态码描述
        /// </summary>
        public string StatusCodeDes { get; set; }
    }
}