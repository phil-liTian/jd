using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    /// <summary>
    /// 用来配置业务默认小程序
    /// </summary>

    [Route("BusinessMiniApp")]
    public class BusinessMiniAppController : ApiControllerBase
    {
        private BusinessMiniAppService businessMiniAppService;


        public BusinessMiniAppController()
        {
            businessMiniAppService = new BusinessMiniAppService();
        }

        /// <summary>
        /// 更新业务和小程序的默认关系
        /// </summary>
        /// <param name="businessMiniApp"></param>
        [HttpPost]
        [Route("SetBusinessDefaultApp")]
        public async Task<APIResponse<SetBusinessDefaultAppModel>> SetBusinessDefaultApp(SetBusinessDefaultAppRequest request)
        {
            APIResponse<SetBusinessDefaultAppModel> response = new APIResponse<SetBusinessDefaultAppModel>();
            try
            {
                if (request.UseEnvironmentType == 0)
                {
                    request.UseEnvironmentType = Enum.UseEnvironmentType.MiniApp;
                }
                return await businessMiniAppService.SetBusinessDefaultApp(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// 获取业务和小程序的默认关系
        /// </summary>
        /// <param name="businessMiniApp"></param>
        [HttpPost]
        [Route("GetBusinessDefaultApp")]
        public async Task<APIResponse<GetBusinessDefaultAppModel>> GetBusinessDefaultApp(GetBusinessDefaultAppRequest request)
        {
            APIResponse<GetBusinessDefaultAppModel> response = new APIResponse<GetBusinessDefaultAppModel>();
            try
            {
                return await businessMiniAppService.GetBusinessDefaultApp(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// 得到平台通用码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCommonCode")]
        public async Task<APIResponse<GetCommonCodeModel>> GetCommonCode(GetCommonCodeRequest request)
        {
            APIResponse<GetCommonCodeModel> response = new APIResponse<GetCommonCodeModel>();
            try
            {
                return await businessMiniAppService.GetCommonCode(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// 获取默认通用码地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDefaultCommonCode")]
        public async Task<APIResponse<GetDefaultCommonCodeModel>> GetDefaultCommonCode(GetDefaultCommonCodeRequest request)
        {
            return await businessMiniAppService.GetDefaultCommonCode(request);
        }

    }
}
