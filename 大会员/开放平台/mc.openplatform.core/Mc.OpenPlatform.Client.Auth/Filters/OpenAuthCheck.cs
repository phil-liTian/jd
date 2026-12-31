using Mc.OpenPlatform.Client.Auth.Client;
using Mc.OpenPlatform.Client.Auth.Models;
using Mc.OpenPlatform.Client.Auth.Models.DTO;
using Mc.OpenPlatform.Client.Auth.Models.Enum;
using Mc.OpenPlatform.Client.Auth.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NLog;
using Raven.Rpc.IContractModel;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.Client.Auth.Filters
{
    /// <summary>
    /// 开放平台-身份认证及鉴权
    /// </summary>
    public class OpenAuthCheck : ActionFilterAttribute
    {
        private static readonly NLog.ILogger _logger = LogManager.GetLogger("OpenAuthCheck", typeof(OpenAuthCheck));
        /// <summary>
        /// 客户端名称
        /// </summary>
        private string ClientName;

        /// <summary>
        /// OpenAuth
        /// </summary>
        public OpenAuthCheck(string clientName = "OpenAPI")
        {
            ClientName = clientName;
        }


        public override async Task OnActionExecutionAsync(ActionExecutingContext actionContext, ActionExecutionDelegate next)
        {
            //如果用户方位的Action带有AllowAnonymousAttribute，则不进行授权验证
            if (actionContext.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any())
            {
                return;
            }
            await CheckOpenAuth(actionContext);
            await base.OnActionExecutionAsync(actionContext, next);
        }

        /// <summary>
        /// CheckOpenAuth
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        private async Task CheckOpenAuth(ActionExecutingContext actionContext)
        {
            try
            {
                var result = ResponseBuilder.Create(RstCode.Success);

                //GetHttpContextBase
                var context = actionContext.HttpContext;
                //取得应用ID
                var appID = context.Request.Headers[nameof(WebConfig.AppID)];
                //取得公钥
                var publicKey = context.Request.Headers[nameof(WebConfig.PublicKey)];
                //时间戳
                var timeStamp = context.Request.Headers[nameof(WebConfig.TimeStamp)];
                //签名字符串
                var sign = context.Request.Headers[nameof(WebConfig.Sign)];
                //商场ID
                var mallID = context.Request.Headers[nameof(WebConfig.MallID)];
                //重定向判断
                var isRedirect = context.Request.Headers[nameof(WebConfig.IsRedirect)].Any() ? "1" : "0";

                //请求接口的域名
                var host = context.Request.Headers["HOST"];
                //传入数据
                context.Request.Body.Position = 0L;
                var jsonData = new StreamReader(context.Request.Body, Encoding.UTF8).ReadToEnd();
                string Req_APIName = context.Request.Path;
                string Req_APIName_Check = !isRedirect.Equals("1") ? Req_APIName : Req_APIName.ToLower().Replace("/main", "");

                //CheckOpenAuthParam
                var request = new CheckOpenAuthParam()
                {
                    ClientName = ClientName,
                    APIName = Req_APIName_Check,
                    AppID = appID,
                    MallID = mallID,
                    PublicKey = publicKey,
                    TimeStamp = timeStamp,
                    Sign = sign,
                    Host = host,
                    JsonData = jsonData,
                    TraceID = Guid.NewGuid().ToString("N")
                };

                var checkResult = await APIClient.GetInstance.CheckOpenAuthAsync(request);
                if (checkResult.Code != RstCode.Success)
                {
                    result.Code = checkResult.Code;
                    result.Message = checkResult.Message;

                    actionContext.Result = new JsonResult(result); ;
                }
                else
                {
                    //是否需要重定向(到接口配置)
                    bool isNeedRedirect = checkResult.Data == null ? false : checkResult.Data.IsRedirect;
                    //判断请求路径是否要路由到接口配置
                    bool isRoutoConfig = Req_APIName.ToLower().Contains("main");

                    if (isNeedRedirect && !isRoutoConfig)
                    {
                        //判断请求路径是否要路由到接口配置
                        string scheme = host.Contains("101") ? "http" : "https";
                        string hostOpen = string.Format("{0}://{1}/", scheme, host);
                        string redirectUrl = string.Format("Main{0}", Req_APIName);

                        WebClientOpen.PostInit(postUrl: hostOpen, appID: appID, publicKey: publicKey, privateKey: checkResult.Data.PrivateKey);
                        var resultNew = await WebClientOpen.Post(redirectUrl, jsonData, mallID, isRedirect = "1");

                        actionContext.Result = new JsonResult(resultNew);
                    }
                    else
                    {
                        actionContext.ActionArguments.Add(nameof(WebConfig.BasicInfo), checkResult.Data);
                        actionContext.ActionArguments.Add(nameof(WebConfig.Mc_JsonData), jsonData);
                        var controller = actionContext.Controller as Controller;
                        controller.ViewData[nameof(WebConfig.BasicInfo)] = checkResult.Data;
                        controller.ViewData[nameof(WebConfig.Mc_JsonData)] = jsonData;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "CheckOpenAuth Error");
            }

        }

    }
}