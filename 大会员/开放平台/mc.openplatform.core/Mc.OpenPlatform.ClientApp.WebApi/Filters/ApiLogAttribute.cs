using Mc.OpenPlatform.Client.Auth.Models.DTO;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.WebApi.Util;
using Mc.OpenPlatform.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNetCore.Authorization;
using Mc.Web.Util;
using Nest;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System.Diagnostics;

namespace Mc.OpenPlatform.ClientApp.WebApi.Filters
{
    /// <summary>
    /// 开放平台-日志记录
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class ApiLogAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 日志服务
        /// </summary>
        private static APILogService logService = new APILogService();
        private readonly ILogger _logger =Entity.RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<ApiLogAttribute>();
        private static Stopwatch sw;


        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {

            AddOpenApiLogRequest(actionContext).GetAwaiter().GetResult();

            base.OnActionExecuting(actionContext);
        }


        public override void OnActionExecuted(ActionExecutedContext actionExecutedContext)
        {
            //AddOpenApiLog
            AddOpenApiLogResponse(actionExecutedContext).GetAwaiter().GetResult();

            base.OnActionExecuted(actionExecutedContext);
        }

        /// <summary>
        /// AddOpenApiLogRequest
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        private async Task AddOpenApiLogRequest(ActionExecutingContext actionContext)
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                var Request = actionContext.HttpContext.Request;

                //取得应用ID
                var appID = Request.Headers.GetValue(nameof(WebConfig.AppID)).FirstOrDefault();
                //取得公钥
                var publicKey = Request.Headers.GetValue(nameof(WebConfig.PublicKey)).FirstOrDefault();
                //时间戳
                var timeStamp = Request.Headers.GetValue(nameof(WebConfig.TimeStamp)).FirstOrDefault();
                //签名字符串
                var sign = Request.Headers.GetValue(nameof(WebConfig.Sign)).FirstOrDefault();

                //请求接口的域名
                var host = Request.Headers.GetValue("HOST").FirstOrDefault();
                //传入数据
                var stream =  Request.Body;
                var bytes = new byte[stream.Length];
                stream.Position = 0;
                await stream.ReadAsync(bytes, 0, bytes.Length);
                var jsonData = System.Text.Encoding.UTF8.GetString(bytes);//Default

                string Req_APIName = Request.Path;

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
                Request.Headers.Add(nameof(WebConfig.Mc_LogTraceID), apiLog.ID);

                #endregion
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddOpenApiLogRequest");
            }
        }

        /// <summary>
        /// AddOpenApiLogResponse
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        private async Task AddOpenApiLogResponse(ActionExecutedContext actionExecutedContext)
        {
            try
            {
                var Request = actionExecutedContext.HttpContext.Request;
                var Response = actionExecutedContext.HttpContext.Response;
                var controller = actionExecutedContext.Controller as Controller;
                object config = controller.ViewData[nameof(WebConfig.BasicInfo)];
                var entity = (Authority)config;
                if (entity == null)
                {
                    entity = new Authority();
                }

                //日志追踪ID
                var LogTraceID = string.Empty;
                if (Request.Headers.ContainsKey(nameof(WebConfig.Mc_LogTraceID)))
                {
                    LogTraceID = Request.Headers.GetValue(nameof(WebConfig.Mc_LogTraceID)).FirstOrDefault();
                }

                //时间戳
                var timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");

                var returnData = string.Empty;
                //判断是否存在返回结果
                if (Response != null && !string.IsNullOrWhiteSpace(entity.AppID))
                {

                    ObjectResult objectResult = actionExecutedContext.Result as ObjectResult;
                    if (objectResult != null)
                    {
                        IResponseModel responseModel = objectResult.Value as IResponseModel;
                        if (responseModel != null)
                        {
                            returnData = JsonConvert.SerializeObject(responseModel);
                        }
                    }

                    //生成签名字符串
                    var encryptString = "{publicKey:" + entity.PublicKey + ",timeStamp:" + timeStamp + ",data:" + returnData + ",privateKey:" + entity.PrivateKey + "}";
                    var sign = Mc.Web.Util.EncryptHelper.MD5EncryptTo16V2(encryptString);

                    //传入数据
                    var stream = Request.Body;
                    var bytes = new byte[stream.Length];
                    stream.Position = 0;
                    await stream.ReadAsync(bytes, 0, bytes.Length);
                    var jsonData = System.Text.Encoding.UTF8.GetString(bytes);//Default


                    #region 新增接口日志
                    var apiLog = new Entity.Log.APILog();
                    apiLog.APIName = entity.APIName;
                    apiLog.AppID = entity.AppID;
                    apiLog.PublicKey = entity.PublicKey;
                    apiLog.TimeStamp = timeStamp;
                    apiLog.Sign = sign;
                    apiLog.TraceID = LogTraceID;
                    apiLog.Context = returnData;
                    await logService.AddAPILog(apiLog);
                    #endregion
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddOpenApiLogResponse");
            }
        }

    }
}