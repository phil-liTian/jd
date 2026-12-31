using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Results
{
    public class JsonDataResult : ActionResult
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public JsonDataResult()
            : base()
        {
            Code = 0;
        }

        public override Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            var response = context.HttpContext.Response;

            response.ContentType = ContentType ?? "application/json";
            var res = this.ToJson();

            response.BodyWriter.WriteAsync(Encoding.UTF8.GetBytes(res));
            response.CompleteAsync();

            return base.ExecuteResultAsync(context);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string ToJson()
        {
            var res = JsonConvert.SerializeObject(new { m = Code, e = Message }, settings);
            return res;
        }
    }

    public class JsonDataResult<T> : JsonDataResult
    {
        public T Data { get; set; }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public JsonDataResult()
            : base()
        {
        }

        public JsonDataResult(T data)
            : base()
        {
            Data = data;
        }

        public override Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
                throw new ArgumentNullException("context");

            var response = context.HttpContext.Response;

            response.ContentType = ContentType ?? "application/json";
            var res = this.ToJson();

            response.BodyWriter.WriteAsync(Encoding.UTF8.GetBytes(res));
            response.CompleteAsync();

            return base.ExecuteResultAsync(context);
        }

        public override string ToJson()
        {
            var res = JsonConvert.SerializeObject(new { m = Code, e = Message, d = Data }, settings);
            return res;
        }

    }
}
