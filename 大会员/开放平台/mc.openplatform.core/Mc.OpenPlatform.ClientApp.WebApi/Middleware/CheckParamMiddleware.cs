using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Basic;
using Raven.Serializer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Mc.Web.Util;

namespace Mc.OpenPlatform.ClientApp.WebApi.Middleware
{
    /// <summary>
    /// 传入数据验证-中间件(废弃)
    /// </summary>
    public class CheckParamMiddleware 
    {
        #region 类初始化

        /// <summary>
        /// 日志服务
        /// </summary>
        private static APILogService logService = new APILogService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        #endregion

        private readonly RequestDelegate _next;
        /// <summary>
        /// 构造函数，第一个参数必须为 OwinMiddleware对象;
        /// 第一个参数是固定的，后边还可以添加自定义的其它参数
        /// </summary>
        /// <param name="next">下一个中间件</param>
        public CheckParamMiddleware(RequestDelegate next)

        {
            _next = next;
        }

        /// <summary>
        /// 处理用户请求的具体方法，该方法是必须的
        /// </summary>
        /// <param name="context">OwinContext对象</param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext context)
        {
            #region Test Invoke

            //如果等于这个接口则做什么事情
            string path = context.Request.Path.Value;
            if (!string.IsNullOrWhiteSpace(path) && path.ToLower().Equals("/test/invoke"))
            {
                await context.Response.WriteAsync("OK");//直接返回消息
                //await Next.Invoke(context);//或进入TestController
                return;
            }
            #endregion

            int length = Convert.ToInt32(context.Request.Headers["Content-Length"]);
            //取得应用ID
            var appID = context.Request.Headers.GetValue(nameof(WebConfig.AppID)).ToString().Trim();
            //取得公钥
            var publicKey = context.Request.Headers.GetValue(nameof(WebConfig.PublicKey)).ToString().Trim();
            //时间戳
            var timeStamp = context.Request.Headers.GetValue(nameof(WebConfig.TimeStamp)).ToString().Trim();
            //签名字符串
            var sign = context.Request.Headers.GetValue(nameof(WebConfig.Sign)).ToString().Trim();
            //取得商场ID
            var mallId = context.Request.Headers.GetValue(nameof(WebConfig.MallID));
            //请求接口的域名
            var host = context.Request.Headers.GetValue("REMOTE-HOST");
            //传入数据
            var bytes = new byte[length];
            await context.Request.Body.ReadAsync(bytes, 0, bytes.Length);
            var jsonData = System.Text.Encoding.Default.GetString(bytes);

            CheckAPIAuthority Config = null;
            string Req_APIName = context.Request.Path.Value;

            #region 新增接口日志

            var apiLog = new Entity.Log.APILog();
            apiLog.APIName = Req_APIName;
            apiLog.AppID = appID;
            apiLog.PublicKey = publicKey;
            apiLog.TimeStamp = timeStamp;
            apiLog.Sign = sign;
            apiLog.Context = jsonData;
            apiLog.RequestHost = host;
            await logService.AddAPILog(apiLog);
            //把日志追踪ID加入Http请求头
            context.Request.Headers.Add(nameof(WebConfig.Mc_LogTraceID), new string[] { apiLog.ID });

            #endregion

            //获取去除版本号的接口名称
            var apiName = Regex.Replace(context.Request.Path.Value.ToLower(), @"[/v]\d[/]", "");

            apiName = apiName.Substring(apiName.Length - 1, 1) == "/" ? apiName : apiName + "/";
            switch (apiName)
            {
                default:
                    #region 接口权限验证

                    var checkResult = await authService.CheckAPIAuthority(appID, publicKey, apiName, mallId);
                    if (checkResult.Code != 1)
                    {
                        context.Response.ContentType = "application/json; charset=utf-8";
                        checkResult.Data = null;

                        #region 新增返回日志

                        var apiLog_Return = new Entity.Log.APILog();
                        apiLog_Return.APIName = Req_APIName;
                        apiLog_Return.AppID = appID;
                        apiLog_Return.PublicKey = publicKey;
                        apiLog_Return.TimeStamp = timeStamp;
                        apiLog_Return.Sign = sign;
                        apiLog_Return.TraceID = apiLog.ID;
                        apiLog_Return.Context = Newtonsoft.Json.JsonConvert.SerializeObject(checkResult);
                        apiLog_Return.RequestHost = host;
                        await logService.AddAPILog(apiLog_Return);

                        #endregion

                        await context.Response.WriteAsync(Newtonsoft.Json.JsonConvert.SerializeObject(checkResult));//结束请求返回数据
                        return;
                    }
                    checkResult.Data.Mc_LogTraceID = apiLog.ID;
                    checkResult.Data.APIName = Req_APIName;
                    Config = checkResult.Data;

                    #endregion

                    #region 验证签名字符串

                    var encryptString = "{publicKey:" + publicKey + ",timeStamp:" + timeStamp + ",data:" + jsonData + ",privateKey:" + Config.PrivateKey + "}";
                    var checkSing = Mc.Web.Util.EncryptHelper.MD5EncryptTo16V2(encryptString);
                    // 签名校验---------------------------------------------------------------------------------------------------------------------------------------------
                    if (!checkSing.Equals(sign))// && false)
                    {
                        var result = new APIResponse();
                        result.Code = (int)ClientCode.SignError;
                        result.Message = ClientCode.SignError.Description();
                        context.Response.ContentType = "application/json; charset=utf-8";

                        #region 新增返回日志

                        var apiLog_Return = new Entity.Log.APILog();
                        apiLog_Return.APIName = Req_APIName;
                        apiLog_Return.AppID = appID;
                        apiLog_Return.PublicKey = publicKey;
                        apiLog_Return.TimeStamp = timeStamp;
                        apiLog_Return.Sign = sign;
                        apiLog_Return.TraceID = apiLog.ID;
                        apiLog_Return.Context = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                        apiLog_Return.RequestHost = host;
                        await logService.AddAPILog(apiLog_Return);

                        #endregion

                        await context.Response.WriteAsync(Newtonsoft.Json.JsonConvert.SerializeObject(result));//结束请求返回数据
                        return;
                    }

                    #endregion
                    break;
            }

            //把【配置信息】传到后面继续处理
            context.Items.Add(nameof(WebConfig.BasicInfo), Config);
            //把【传入数据】传到后面继续处理
            context.Items.Add(nameof(WebConfig.Mc_JsonData), jsonData);
            await _next(context);
        }
    }
}
