using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.Open.ExpressService.HostWeb.Common;
using ShoppingMall.Open.ExpressService.HostWeb.Core;
using System.Web;

namespace ShoppingMall.Open.ExpressService.HostWeb.Filters
{
    /// <summary>
    /// 请求参数处理
    /// </summary>
    public class ActionParamParseFilterAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 请求执行前
        /// </summary>
        /// <param name="content"></param>
        public override void OnActionExecuting(ActionExecutingContext content)
        {
            var arguments = content.ActionArguments;
            //var request = arguments.Select(item => item.Value).OfType<RequestBase>().FirstOrDefault();

            if (arguments.Count<=0)
            {
                throw new UserFriendlyException(CodeEnum.MessageIsNotFull, "检测到非法请求！");
            }

            //string appId = HttpContext.Current.Request.Headers["appId"];
            //string appSecret = HttpContext.Current.Request.Headers["appSecret"];
            
            ////验证appId, appSecret
            //if (appId!=WebConfig.JDProductAppId || appSecret!=WebConfig.JDProductAppSecret)
            //{
            //    throw new UserFriendlyException(CodeEnum.SignFailed, "检测到非法请求！");
            //}

            base.OnActionExecuting(content);
        }

        /// <summary>
        /// 字符处理
        /// </summary>
        private class StringTrimConverter : JsonConverter
        {
            public override bool CanConvert(Type objectType)
            {
                return objectType.FullName == "System.String";
            }

            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                if (reader.TokenType == JsonToken.Null)
                {
                    return null;
                }

                if (reader.TokenType == JsonToken.String)
                {
                    return reader.Value.ToString().Trim();
                }

                return null;
            }

            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
            {
                throw new NotSupportedException();
            }
        }
    }
}