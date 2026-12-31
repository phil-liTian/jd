using Mallcoo.LiteApp.API.HostCore.Core;
using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Business;
using Microsoft.AspNetCore.Mvc;
using Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppCode.Request;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("WxMiniAppCode/[action]")]
    public class WxMiniAppCodeController : ApiControllerBase
    {
        private WxMiniAppCodeService _appCodeService;

        public WxMiniAppCodeController()
        {
            _appCodeService = new WxMiniAppCodeService();
        }

        [HttpPost]

        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetWxaCode(GetWxMiniAppWxaCodeRequest request)
        {
            var response = new APIResponse<WxMiniAppWxaCodeModel>();
            try
            {
                var imageDatas = await _appCodeService.GetWxaCode(request, WebConfig.MiniAppMainPath);
                response.Data = imageDatas;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.ToString();
                return response;
            }
        }

        [HttpPost]
        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetPathWxaCode(GetWxMiniAppWxaCodePathRequest request)
        {
            var response = new APIResponse<WxMiniAppWxaCodeModel>();
            try
            {
                var imageDatas = await _appCodeService.GetWxaCode(request, WebConfig.MiniAppMainPath, request.Path);
                response.Data = imageDatas;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.ToString();
                return response;
            }
        }

        [HttpPost]
        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetPathWxaCodeUnlimit(GetWxMiniAppWxaCodePathRequest request)
        {
            var response = new APIResponse<WxMiniAppWxaCodeModel>();
            try
            {
                var imageDatas = await _appCodeService.GetWxaCodeUnlimit(request, WebConfig.MiniAppMainPath);
                response.Data = imageDatas;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.ToString();
                return response;
            }
        }

        /// <summary>
        /// 不处理路径path
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<WxMiniAppWxaCodeModel>> GetPathWxaCodeUnlimit2(GetWxMiniAppWxaCodePathRequest request)
        {
            var response = new APIResponse<WxMiniAppWxaCodeModel>();
            try
            {
                var imageDatas = await _appCodeService.GetWxaCodeUnlimit(request, WebConfig.MiniAppMainPath, false);
                response.Data = imageDatas;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.ToString();
                return response;
            }
        }

        [HttpPost]
        public async Task<APIResponse<List<MallWxMiniAppWxaCodeModel>>> GetMallWxaCodes(GetMallWxMiniAppWxaCodesRequest request)
        {
            APIResponse<List<MallWxMiniAppWxaCodeModel>> response = new APIResponse<List<MallWxMiniAppWxaCodeModel>>();
            try
            {
                var appImageBytesList = await _appCodeService.GetMallWxaCodes(request, WebConfig.MiniAppMainPath);
                response.Data = appImageBytesList;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.Message;
                return response;
            }
        }

        [HttpPost]
        public async Task<APIResponse<GetMallWxMiniAppWxaCodeModel>> GetMallWxaCode(GetMallWxMiniAppWxaCodeRequest request)
        {
            var response = new APIResponse<GetMallWxMiniAppWxaCodeModel>();
            try
            {
                var imageBase64Datas = await _appCodeService.GetMallWxaCode(request, WebConfig.MiniAppMainPath);
                response.Data = imageBase64Datas;
                return response;
            }
            catch (McException ex)
            {
                response.Code = ex.Code;
                response.Message = ex.Message;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 添加小程序短码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GetWxaShortCodeResponse>> GetWxaShortCode(GetWxaShortCodeRequest request)
        {
            return await _appCodeService.AddShortCode(request);
        }

        /// <summary>
        /// 添加小程序短码,不生成微信二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GetWxaShortCodeResponse>> GetShortCode(GetWxaShortCodeRequest request)
        {
            return await _appCodeService.AddShortCodeNoImage(request);
        }

        /// <summary>
        /// 获取小程序码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GetWxaShortCodeOrignResponse>> GetWxaShortCodeOrign(GetWxaShortCodeOrignRequest request)
        {
            return await _appCodeService.GetShortCode(request);
        }

        /// <summary>
        /// url schema功能
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GenerateSchemeResponse>> GenerateScheme(GenerateSchemeRequest request)
        {
            return await _appCodeService.GenerateScheme(request);
        }
        /// <summary>
        /// 生成猫酷短链接
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<string>> GetMallShortUrl(GetMallShortUrlRequest request)
        {
            return await _appCodeService.GetMallShortUrl(request);
        }
        /// <summary>
        /// 添加小程序短码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GetWxaShortCodeResponse>> GetWxaShortCodeV2(GetWxaShortCodeRequest request)
        {
            return await _appCodeService.AddShortCodeV2(request);
        }
    }
}
