using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    ///WxMiniAppCode
    /// </summary>
    [Route("api/WxMiniAppCode")]
    public class WxMiniAppCodeController : ApiControllerBase
    {
        /// <summary>
        /// 获取小程序appId的小程序码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetWxaCode")]
        public async Task<IActionResult> GetWxaCode(string appId, string path)
        {
            var resp = new HttpResponseMessage();

            if (string.IsNullOrEmpty(appId))
            {

                return CreateContent(CreateDefaultImageBytes());
            }

            try
            {
                var param = new GetWxMiniAppWxaCodePathRequest()
                {
                    MiniAppId = appId,
                    Path = path
                };
                var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPathWxaCodeAsync(param);
                if (response.Code != Mallcoo.LiteApp.Code.ApiReponseCode.Success || response.Data == null || string.IsNullOrEmpty(response.Data.ImageBASE64Data))
                {
                    return CreateContent(CreateDefaultImageBytes());
                }
                return CreateContent(response.Data.ImageBASE64Data);
            }
            catch (Exception ex)
            {
                return CreateContent(CreateDefaultImageBytes());
            }
        }


        /// <summary>
        /// 获取小程序appId的小程序码,没次数限制的
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetWxaCodeUnlimit")]
        public async Task<IActionResult> GetWxaCodeUnlimit(string appId, string path)
        {
            var resp = new HttpResponseMessage();

            if (string.IsNullOrEmpty(appId))
            {
                return CreateContent(CreateDefaultImageBytes());
            }

            try
            {
                var param = new GetWxMiniAppWxaCodePathRequest()
                {
                    MiniAppId = appId,
                    Path = path
                };
                var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPathWxaCodeUnlimitAsync(param);
                if (response.Code != Mallcoo.LiteApp.Code.ApiReponseCode.Success || response.Data == null || string.IsNullOrEmpty(response.Data.ImageBASE64Data))
                {
                    
                    return CreateContent(CreateDefaultImageBytes());
                }
                
                return CreateContent(response.Data.ImageBASE64Data);
            }
            catch (Exception ex)
            {
                return CreateContent(CreateDefaultImageBytes());
            }
        }

        /// <summary>
        /// 获取小程序appId的小程序码,没次数限制的 对path不做特殊处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetWxaCodeUnlimit2")]
        public async Task<IActionResult> GetWxaCodeUnlimit2(string appId, string path)
        {
            var resp = new HttpResponseMessage();

            if (string.IsNullOrEmpty(appId))
            {
                return CreateContent(CreateDefaultImageBytes());
            }

            try
            {
                var param = new GetWxMiniAppWxaCodePathRequest()
                {
                    MiniAppId = appId,
                    Path = path
                };
                var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPathWxaCodeUnlimit2Async(param);
                if (response.Code != Mallcoo.LiteApp.Code.ApiReponseCode.Success || response.Data == null || string.IsNullOrEmpty(response.Data.ImageBASE64Data))
                {

                    return CreateContent(CreateDefaultImageBytes());
                }
                return CreateContent(response.Data.ImageBASE64Data);
            }
            catch (Exception ex)
            {                
                return CreateContent(CreateDefaultImageBytes());
            }
        }

        /// <summary>
        /// 获取小程序短码
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetWxaShortCode")]
        public async Task<IActionResult> GetWxaShortCode(string appId, string path, long mallId)
        {
            GetWxaShortCodeRequest request = new GetWxaShortCodeRequest()
            {
                AppId = appId,
                MallId = mallId,
                OrignText = path
            };
            var resp = new HttpResponseMessage();
            var result = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxaShortCodeAsync(request);
            if (result.Code != ApiReponseCode.Success) {
                return NoContent();
            } 
            return CreateContent(result.Data.Base64Image);
        }

        /// <summary>
        /// 获取小程序短码的原文
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetWxaShortCodeOrign")]
        public async Task<ResponseModel<GetWxaShortCodeOrignResponse>> GetWxaShortCodeOrign(GetWxaShortCodeOrignRequest request)
        {
            var result = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxaShortCodeOrignAsync(request);
            return ModelConvert(result);
        }

        /// <summary>
        /// 查询当前小程序的基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetBasicAppMessageRequest")]
        public async Task<ResponseModel<GetBasicAppMessageModel>> GetBasicAppMessageRequest(GetBasicAppMessageRequest request)
        {
            var result = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetBasicAppMessageAsync(request);
            return ModelConvert(result);
        }

        /// <summary>
        /// 生成小程序Url Schema
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GenerateSchemeRequest")]
        public async Task<ResponseModel<GenerateSchemeResponse>> GenerateSchemeRequest(GenerateSchemeRequest request)
        {
            var result = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GenerateSchemeAsync(request);
            return ModelConvert(result);
        }

        /// <summary>
        /// 获取默认通用码地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDefaultCommonCode")]
        public async Task<ResponseModel<GetDefaultCommonCodeModel>> GetDefaultCommonCode(GetDefaultCommonCodeRequest request)
        {
            var result = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetDefaultCommonCodeAsync(request);
            return ModelConvert(result);
        }

        #region 私有方法

        private IActionResult CreateContent(string imageBytes)
        {
            if (!string.IsNullOrEmpty(imageBytes))
            {
                return File(Convert.FromBase64String(imageBytes), "image/png");
            }
            return NoContent();
        }

        private string CreateDefaultImageBytes()
        {
            //var imgPath = System.Web.Hosting.HostingEnvironment.MapPath("~/defaultappcode.jpg");
            //var imgBytes = File.ReadAllBytes(imgPath);
            //return imgBytes;
            return null;
        }

        #endregion

        #region
        /// <summary>
        /// 获取小程序短码
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetWxaShortCodeV2")]
        public async Task<IActionResult> GetWxaShortCodeV2(string appId, string path, long mallId)
        {
            GetWxaShortCodeRequest request = new GetWxaShortCodeRequest()
            {
                AppId = appId,
                MallId = mallId,
                OrignText = path
            };
            var resp = new HttpResponseMessage();
            var result = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxaShortCodeV2Async(request);
            if (result.Code != ApiReponseCode.Success)
            {
                return NoContent();
            }
            if (!string.IsNullOrEmpty(result.Data.ImageUrl)) {
                return Redirect(result.Data.ImageUrl);
            }
            return CreateContent(result.Data.Base64Image);
        }
        #endregion
    }
}