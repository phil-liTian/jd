using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.Code;
using ShoppingMall.Service.HostCore.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;

namespace ShoppingMall.Service.HostCore.Filter
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ApiExceptionFilterAttribute()
        {
        }

        /// <summary>
        /// API异常处理
        /// </summary>
        /// <param name="context"></param>
        public override void OnException(ExceptionContext context)
        {
            try
            {
                var builder = new StringBuilder();
                var response = new Raven.Rpc.IContractModel.ResponseModel<object>();
                var returns = new HttpResponseMessage(HttpStatusCode.OK);

                if (context.Exception as UserFriendlyException != null)
                {
                    response.Code = (context.Exception as UserFriendlyException).ErrorCode.GetValue();
                    response.Message = context.Exception.Message;
                }

                else if (context.Exception as ValidationException != null)
                {
                    foreach (var member in (context.Exception as ValidationException).ValidationResult.MemberNames)
                    {
                        builder.Append("[").Append(member).Append("]").Append((context.Exception as ValidationException).ValidationResult.ErrorMessage);
                    }
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = CodeEnum.ParamsError.GetDesc();
                }
                else if (context.Exception != null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = context.Exception.Message;
                }

                context.Result = new JsonResult(response);

                base.OnException(context);
            }
            catch { }
        }
    }
}