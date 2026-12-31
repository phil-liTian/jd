using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.WebApi.Util;
using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Model;
using Mc.OpenPlatform.Service2.ContractModel.DTO.Service.Param;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Linq;
using Mc.Web.Util;
using Microsoft.AspNetCore.Authorization;

namespace Mc.OpenPlatform.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 主入口-配置接口
    /// </summary>
    public class MainController: Mc.OpenPlatform.ClientApp.WebApi.Area.BaseController
    {
        /// <summary>
        /// PostCall1
        /// </summary>
        /// <param name="data"></param>
        /// <param name="biz1"></param>
        /// <param name="version"></param>
        /// <param name="act1"></param>
        /// <param name="act2"></param>
        /// <param name="act3"></param>
        /// <param name="biz2"></param>
        /// <returns></returns>
        [Route("Main/{biz1:regex(^[[a-zA-Z]]*$)}/{version:regex(^[[vV0-9]]*$)}/{act1:regex(^[[a-zA-Z]]*$)}")]
        [Route("Main/{biz1:regex(^[[a-zA-Z]]*$)}/{version:regex(^[[vV0-9]]*$)}/{act1:regex(^[[a-zA-Z]]*$)}/{act2:regex(^[[a-zA-Z]]*$)}")]
        [Route("Main/{biz1:regex(^[[a-zA-Z]]*$)}/{version:regex(^[[vV0-9]]*$)}/{act1:regex(^[[a-zA-Z]]*$)}/{act2:regex(^[[a-zA-Z]]*$)}/{act3:regex(^[[a-zA-Z]]*$)}")]
        [Route("Main/{biz1:regex(^[[a-zA-Z]]*$)}/{biz2:regex(^[[a-zA-Z]]*$)}/{version:regex(^[[vV0-9]]*$)}/{act1:regex(^[[a-zA-Z]]*$)}")]
        [Route("Main/{biz1:regex(^[[a-zA-Z]]*$)}/{biz2:regex(^[[a-zA-Z]]*$)}/{version:regex(^[[vV0-9]]*$)}/{act1:regex(^[[a-zA-Z]]*$)}/{act2:regex(^[[a-zA-Z]]*$)}")]
        [Route("Main/{biz1:regex(^[[a-zA-Z]]*$)}/{biz2:regex(^[[a-zA-Z]]*$)}/{version:regex(^[[vV0-9]]*$)}/{act1:regex(^[[a-zA-Z]]*$)}/{act2:regex(^[[a-zA-Z]]*$)}/{act3:regex(^[[a-zA-Z]]*$)}")]
        public async Task<ApiConfigInvokeResponse> PostCall1([FromBody] Object data, string biz1, string version, string act1, string act2 = null, string act3 = null, string biz2 = null)
        {
            var url = HttpContext.Request.Path.Value;

            //重定向判断
            var isRedirect = "0";
            bool hasRedirect = HttpContext.Request.Headers.ContainsKey("IsRedirect");

            if (hasRedirect)
            {
                var values = Request.Headers.GetValue(nameof(WebConfig.IsRedirect));
                isRedirect=values.FirstOrDefault();
            }

            if (!string.IsNullOrEmpty(url) && isRedirect.Equals("1"))
            {
                url = url.ToLower().Replace("/main/", "");
            }


            var request = Newtonsoft.Json.JsonConvert.SerializeObject(data);

            var basicInfo = GetBasicInfo();

            var result = await CallAPIConfig(url, data, basicInfo);

            return result;
        }


        /// <summary>
        /// 入参解析、调用业务接口、返回值解析
        /// </summary>
        /// <returns></returns>
        private async Task<ApiConfigInvokeResponse> CallAPIConfig(string routeTo, Object data, ContractModel.DTO.API.V1.Basic.CheckAPIAuthority basicInfo)
        {
            var result = new ApiConfigInvokeResponse();

            try
            {
                var apiConfigInvokeParam = new ApiConfigInvokeParam
                {
                    Url = routeTo,
                    Data = data,
                    BasicInfo = basicInfo
                };

                result = await Mc.OpenPlatform.Service2.Client.APIClient.GetInstance.ApiConfigInvokeAsync(apiConfigInvokeParam);
            }
            catch (Exception ex)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = string.Format("Open2.Service调用异常:{0}",ex.StackTrace);
            }

            return result;
        }

        /// <summary>
        /// 入参解析、调用业务接口、返回值解析(Post2)
        /// </summary>
        /// <returns></returns>
        private async Task<APIResponse<Object>> CallAPIConfig2(string routeTo, Object data, ContractModel.DTO.API.V1.Basic.CheckAPIAuthority basicInfo)
        {
            var result = new APIResponse<Object>();

            if (!string.IsNullOrEmpty(routeTo))
            {
                routeTo = routeTo.ToLower().Replace("/main/", "");
            }

            var objData = new { url = routeTo, data = data, basicInfo = basicInfo };
            var jsonData = JsonUtil.ParseToStr(objData);

            //http://open2.service-t.mallcoo.cn/apiConfig/invoke
            var url = string.Format("{0}apiConfig/invoke", WebConfig.Service_Open2);

            var jsonResult = await WebClientOpen.Post2(url, jsonData);

            result.Code = (int)jsonResult["Code"];
            result.Data = (Object)jsonResult["Data"];
            result.Message = (string)jsonResult["Message"];

            return result;
        }


    }
}
