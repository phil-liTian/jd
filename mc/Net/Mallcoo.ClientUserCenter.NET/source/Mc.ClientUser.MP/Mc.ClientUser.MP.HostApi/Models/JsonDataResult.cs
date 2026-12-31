using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Web;
using HttpResponse = Microsoft.AspNetCore.Http.HttpResponse;

namespace Mc.ClientUser.MP.HostApi
{
    public class JsonDataResult : ActionResult
    {
        //
        // 摘要:
        //     序列化设置
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        //
        // 摘要:
        //     结果编码，1为成功
        public int m { get; set; }

        //
        // 摘要:
        //     错误消息
        public string e { get; set; }

        public string ContentType { get; set; }

        public JsonDataResult()
        {
            m = 0;
        }

        //
        // 摘要:
        //     执行结果
        //
        // 参数:
        //   context:
        public override void ExecuteResult(ActionContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException("context");
            }

            HttpResponse response = context.HttpContext.Response;
            response.ContentType = ContentType ?? "application/json";
            string s = ToJson();
            byte[] bytes = Encoding.UTF8.GetBytes(s);
            response.Body.Write(bytes, 0, bytes.Length);
            response.Body.Close();
        }

        public virtual string ToJson()
        {
            return JsonConvert.SerializeObject(new { m, e }, settings);
        }
    }
}