using Microsoft.AspNetCore.Mvc;
using Raven.Rpc.Tracing.Helpers;
using ShoppingMall.Open.Business.Customs;
using ShoppingMall.Open.Business.Model.Customs;
using ShoppingMall.Open.ExpressService.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    /// <summary>
    /// 海关 通知接口(用于报关)
    /// </summary>
    public class CustomsNotifyController : BaseController
    {
        /// <summary>
        /// 海关通知接口
        /// 该接口目前必须为http
        /// 海关请求为post方式（x-www-form-urlencoded）
        /// </summary>
        [Route("Customs/Notify")]
        [HttpPost]
        public async Task<CustomsResult> Notify(CustomsNotifyParam param)
        {
            if (string.IsNullOrWhiteSpace(param.OpenReq)) {
                return CustomsResult.Fail(msg:"未获取到参数");
            }
            return  await CustomsNotifyBusiness.GetInstance.Notify(param, WebConfig.Client_Url);
        }

        /// <summary>
        /// 获取小程序 SchemeUrl 接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("GetScheme")]
        [HttpPost]
        public async Task<GetSchemeUrlResult> GetScheme(GetSchemeUrlRequest request) {

            if (request == null  || string.IsNullOrWhiteSpace(request.Sign) || string.IsNullOrWhiteSpace(request.OriginId) || request.CurrentTime <= 0) {
                return new GetSchemeUrlResult(-1,"参数错误");
            }
            var result= await CustomsNotifyBusiness.GetInstance.GetScheme(request);
            TracingHelper.AddTraceLogsExtensions("Result", result);
            return result;
        }
    }
}
