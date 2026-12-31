using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Results
{
    /// <summary>
    /// 
    /// </summary>
    public class JsonStringResult : ActionResult
    {
        public string ContentType { get; set; }

        /// <summary>
        /// Json Data
        /// </summary>
        public string Data { get; set; }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public JsonStringResult(string data)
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

            response.Write(Data);
            response.End();
        }
    }
}
