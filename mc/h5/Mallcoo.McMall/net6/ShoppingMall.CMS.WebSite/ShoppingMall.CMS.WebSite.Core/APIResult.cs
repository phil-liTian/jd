using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.WebSite.Core
{
    public class APIResult<T> : APIResult
    {
        public T Data { get; set; }

        public APIResult(T data)
            : base()
        {
            Data = data;
        }

        /// <summary>
        /// 执行结果
        /// </summary>
        /// <param name="context"></param>
        public override async Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            var response = context.HttpContext.Response;

            response.ContentType = ContentType ?? "application/json";
            var res = JsonConvert.SerializeObject(new { Code = Code, Message = Message, Data = Data }, settings);
            await response.WriteAsync(res);
        }

    }


    public class APIResult : ActionResult
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        public CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message { get; set; }

        public string ContentType { get; set; }

        public JsonSerializerSettings Settings { get; set; }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public APIResult()
            : base()
        {
            Settings = settings ?? new JsonSerializerSettings();
        }

        /// <summary>
        /// 执行结果
        /// </summary>
        /// <param name="context"></param>
        public override async Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            var response = context.HttpContext.Response;
            response.ContentType = ContentType;

            var result = JsonConvert.SerializeObject(new { Code, Message }, Settings);
            await response.WriteAsync(result);
        }
    }
}
