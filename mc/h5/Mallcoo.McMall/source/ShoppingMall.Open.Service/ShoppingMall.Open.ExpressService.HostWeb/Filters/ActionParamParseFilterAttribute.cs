using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.Open.Business.Utils;
using ShoppingMall.Open.ExpressService.HostWeb.Common;
using ShoppingMall.Open.ExpressService.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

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
        public override void OnActionExecuting(HttpActionContext content)
        {
            var arguments = content.ActionArguments;
            //var request = arguments.Select(item => item.Value).OfType<RequestBase>().FirstOrDefault();

            if (arguments.Count<=0)
            {
                throw new UserFriendlyException(CodeEnum.MessageIsNotFull, "检测到非法请求！");
            }

            string appId = HttpContext.Current.Request.Headers["appId"];
            string appSecret = HttpContext.Current.Request.Headers["appSecret"];
            
            //验证appId, appSecret
            if (appId!=WebConfig.JDProductAppId || appSecret!=WebConfig.JDProductAppSecret)
            {
                throw new UserFriendlyException(CodeEnum.SignFailed, "检测到非法请求！");
            }

            base.OnActionExecuting(content);
        }

        ///// <summary>
        ///// 请求执行前
        ///// </summary>
        ///// <param name="content"></param>
        //public override void OnActionExecutingOld(HttpActionContext content)
        //{
        //    var arguments = content.ActionArguments;
        //    var request = arguments.Select(item => item.Value).OfType<RequestBase>().FirstOrDefault();

        //    if (request == null)
        //    {
        //        throw new UserFriendlyException(CodeEnum.MessageIsNotFull, "检测到非法请求！");
        //    }

        //    //免签Appkey
        //    if (request.AppKey == WebConfig.AppNoSignKey)
        //    {
        //        base.OnActionExecuting(content);
        //        return;
        //    }

        //    // 验证请求时间
        //    var now =DateTime.UtcNow;
        //    if (request.Timestamp.TryDateTime() < now.AddMinutes(-10)
        //        || request.Timestamp.TryDateTime() > now.AddMinutes(+10))
        //    {
        //        throw new UserFriendlyException(CodeEnum.TimeOut, "检测到非法请求！");
        //    }

        //    var modelState = content.ModelState;
        //    if (!modelState.IsValid)
        //    {
        //        string error = string.Empty;
        //        foreach (var key in modelState.Keys)
        //        {
        //            var state = modelState[key];
        //            if (state.Errors.Any())
        //            {
        //                error = state.Errors.First().ErrorMessage;
        //                break;
        //            }
        //        }
        //        if (string.IsNullOrEmpty(error))
        //            error = "参数校验失败";
        //        throw new UserFriendlyException(CodeEnum.ParamsError, error);
        //    }

        //    // 验证签名
        //    Validate(request.GetSign(), request.GetParametersDictionary());

        //    base.OnActionExecuting(content);
        //}

        ///// <summary>
        ///// 验证签名
        ///// </summary>
        ///// <param name="sign"></param>
        ///// <param name="dictionary"></param>
        ///// <returns></returns>
        //private bool Validate(string sign, IDictionary<string, object> dictionary)
        //{
        //    var result = false;
        //    string sign1 = string.Empty;

        //    if (dictionary["AppKey"].TryString() == WebConfig.AppKey)
        //    {
        //        sign1 = SignHelper.SignRequest(dictionary, WebConfig.AppKey);
        //        result = sign1 == sign;
        //    }

        //    if (!result)
        //    {
        //        throw new UserFriendlyException(CodeEnum.SignFailed, "签名验证失败！");
        //    }

        //    return true;
        //}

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