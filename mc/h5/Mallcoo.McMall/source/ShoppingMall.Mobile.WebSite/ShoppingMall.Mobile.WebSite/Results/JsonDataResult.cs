using Newtonsoft.Json;
using ShoppingMall.ClientApp.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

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
            var res = this.ToJson();

            response.Write(res);
            response.End();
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
            var res = this.ToJson();

            response.Write(res);
            response.End();
        }

        public override string ToJson()
        {
            var res = JsonConvert.SerializeObject(new { m = Code, e = Message, d = Data }, settings);
            return res;
        }

    }
}
