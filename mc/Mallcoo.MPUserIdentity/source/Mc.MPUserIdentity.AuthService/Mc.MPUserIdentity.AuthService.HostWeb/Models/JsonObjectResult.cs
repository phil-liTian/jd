using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.AuthService.HostWeb.Models
{
    public class JsonObjectResult : JsonResult
    {
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public JsonObjectResult(object data)
            : base()
        {
            Data = data;
        }

        /// <summary>
        /// 执行结果
        /// </summary>
        /// <param name="context"></param>
        public override void ExecuteResult(ControllerContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            var response = context.HttpContext.Response;

            response.ContentType = ContentType ?? "application/json";
            var res = JsonConvert.SerializeObject(Data, settings);

            response.Write(res);
            response.End();
        }
    }
}