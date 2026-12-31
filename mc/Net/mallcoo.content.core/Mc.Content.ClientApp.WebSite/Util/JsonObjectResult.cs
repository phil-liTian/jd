using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.ClientApp.WebSite.Util
{
    public class JsonObjectResult : ActionResult
    {
        public string ContentType { get; set; }

        public object Data { get; set; }

        public JsonObjectResult(object data, string contentType = null)
        {
            Data = data;
            ContentType = contentType;
        }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

    }
}