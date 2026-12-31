using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.Open.Business.Utils;
using ShoppingMall.Open.ExpressService.HostWeb.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http.Filters;

namespace ShoppingMall.Open.ExpressService.HostWeb.Filters
{
    public class ApiExceptionFilterAttribute: ExceptionFilterAttribute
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
        public override void OnException(HttpActionExecutedContext context)
        {
            try
            {
                var builder = new StringBuilder();
                var response = new JDCallBackResponse<object>();
                var returns = new HttpResponseMessage(HttpStatusCode.OK);

                if (context.Exception as UserFriendlyException != null)
                {
                    response.value = (context.Exception as UserFriendlyException).ErrorBody;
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
                else if (context.Exception!=null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = context.Exception.Message;
                }
                response.success = false;

                context.Response = context.Request.CreateResponse(response);

                base.OnException(context);
            }
            catch { }
        }
    }
}