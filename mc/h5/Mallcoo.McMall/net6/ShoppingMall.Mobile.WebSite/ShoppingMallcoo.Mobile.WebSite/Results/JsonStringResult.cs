using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public override async Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            var response = context.HttpContext.Response;

            response.ContentType = ContentType ?? "application/json";

            await response.BodyWriter.WriteAsync(Encoding.UTF8.GetBytes(Data));
            await response.CompleteAsync();


            await base.ExecuteResultAsync(context);
        }
    }
}
