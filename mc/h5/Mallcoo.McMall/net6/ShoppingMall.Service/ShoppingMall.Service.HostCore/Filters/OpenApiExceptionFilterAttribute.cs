using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Service.HostCore.Common;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;

namespace ShoppingMall.Service.HostCore.Filters
{
    /// <summary>
    /// 对外接口报错返回值
    /// </summary>
    public class OpenApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        /// <summary>
        /// API异常处理
        /// </summary>
        /// <param name="context"></param>
        public override void OnException(ExceptionContext context)
        {
            try
            {
                var response = new ResponseModel();
                response.Code = (int)DownstreamApiCode.SystemError;
                response.Message = "接口错误，请联系客服";

                context.Result = new JsonResult(response);

                base.OnException(context);
            }
            catch { }
        }
    }
}
