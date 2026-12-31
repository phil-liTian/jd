using Newtonsoft.Json;
using System;
using System.Web.Mvc;

namespace Mc.MPAuth.Open.Client.FW
{
    /// <summary>
    /// json返回对象
    /// </summary>
    public class JsonResult : ActionResult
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
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public JsonResult() : base()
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

            response.ContentType = "application/json";
            var res = this.ToJson();

            response.Write(res);
            response.End();
        }

        public virtual string ToJson()
        {
            var res = JsonConvert.SerializeObject(new { Code, Message }, settings);
            return res;
        }
    }

    /// <summary>
    ///  json返回对象
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class JsonDataResult<T> : JsonResult
    {
        /// <summary>
        /// 范型对象
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public JsonDataResult() : base()
        {
        }

        /// <summary>
        /// 范型构造函数
        /// </summary>
        /// <param name="data"></param>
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

            response.ContentType = "application/json";
            var res = this.ToJson();

            response.Write(res);
            response.End();
        }

        /// <summary>
        /// 转正json对象
        /// </summary>
        /// <returns></returns>
        public override string ToJson()
        {
            var res = JsonConvert.SerializeObject(new { Code, Message, Data }, settings);
            return res;
        }

    }
}