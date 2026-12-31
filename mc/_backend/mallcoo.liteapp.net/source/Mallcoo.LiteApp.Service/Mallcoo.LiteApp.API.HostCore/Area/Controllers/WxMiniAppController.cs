using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniApp.Model;
using Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniApp.Request;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("WxMiniApp/[action]")]
    public class WxMiniAppController : ApiControllerBase
    {
        private WxMiniAppService _appService;
        private AliMiniAppService _aliAppService;
        private YunshanfuMiniAppService _yunshanfuMiniAppService;
        public WxMiniAppController()
        {
            _appService = new WxMiniAppService();
            _aliAppService = new AliMiniAppService();
            _yunshanfuMiniAppService = new YunshanfuMiniAppService();
        }
        /// <summary>
        /// 查询已经发布的小程序项目列表(后期将废弃根据Version判断是否发布)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<List<WxMiniAppModel>>> AcquireWxMiniAppList(GetWxMiniAppRequest request)
        {
            if (request.LiteAppType == null) //默认值
            {
                request.LiteAppType = 1;
            }
            APIResponse<List<WxMiniAppModel>> response = new APIResponse<List<WxMiniAppModel>>()
            {
                Code = ApiReponseCode.Success,
                Data = new List<WxMiniAppModel>()
            };
            try
            {
                if (request.LiteAppType == 1 || request.LiteAppType == 0)
                {
                    response = await _appService.GetWxMiniAppList(request.MallID, request.IsPublish, request.MallIdList);
                }

                if (request.LiteAppType == 2 || request.LiteAppType == 0)
                {
                    response?.Data.AddRange((await _aliAppService.GetAliMiniAppList(request.MallID, request.IsPublish, request.MallIdList))?.Data);
                }
                if (request.LiteAppType == 3 || request.LiteAppType == 0)
                {
                    response?.Data.AddRange((await _yunshanfuMiniAppService.GetYunshanfuMiniAppList(request.MallID, request.IsPublish, request.MallIdList))?.Data);
                }
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ApiReponseCode.Error.GetDesc();
                response.Data = new List<WxMiniAppModel>();
                return response;
            }
        }

        /// <summary>
        /// 查询当前小程序的基本信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<GetBasicAppMessageModel>> GetBasicAppMessage(GetBasicAppMessageRequest request)
        {
            return await _appService.GetBasicAppMessage(request);
        }

        /// <summary>
        /// 根据时间段返回
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<List<MallWxMiniAppVersionModel>>> GetMallWxMiniAppVersionList(GetMallWxMiniAppVersionListRequest request) 
        {
            return await _appService.GetMallWxMiniAppVersionList(request);
        }
    }
}
