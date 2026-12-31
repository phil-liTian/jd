using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.Tracing;
using System.Web.Http.Filters;
using ShoppingMall.Service.Core;
using ShoppingMall.General;
using System.Web.Http.Controllers;
using ShoppingMall.ContractModel;
using ShoppingMall.Service.HostCore.Common;
using ShoppingMall.Code;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Service.HostCore.Filter
{
    public class ValidateSignAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 请求执行前
        /// </summary>
        /// <param name="content"></param>
        public override void OnActionExecuting(HttpActionContext content)
        {
            var arguments = content.ActionArguments;
            var request = arguments.Select(item => item.Value).OfType<SignBaseRequest>().FirstOrDefault();

            if (request == null)
            {
                throw new UserFriendlyException(CodeEnum.MessageIsNotFull, "检测到非法请求！");
            }

            //TODO: 1. 验证请求域名是否在白名单中

            // 2. 验证请求时间
            var now = DateTime.UtcNow;
            if (request.Timestamp.TryDateTime() < now.AddMinutes(-10)
                || request.Timestamp.TryDateTime() > now.AddMinutes(+10))
            {
                throw new UserFriendlyException(CodeEnum.TimeOut, "检测到非法请求！");
            }

            // 3. 验证签名
            var validateRes=SignAndValidateHelper.Validate(request.GetSign(), request, WebConfig.App_Secret);

            if (validateRes == false)
            {
                throw new UserFriendlyException(CodeEnum.SignFailed, "验签失败！");
            }

            base.OnActionExecuting(content);
        }
    }
}