using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("WxMiniAppLogInfo")]
    public class WxMiniAppLogInfoController : ApiControllerBase
    {
        /// <summary>
        /// 
        /// </summary>
        private WxMiniAppLogInfoService _appLogInfoService;


        public WxMiniAppLogInfoController()
        {
            _appLogInfoService =  new WxMiniAppLogInfoService();
        }

        [HttpPost]
        [Route("AddLogInfoList")]
        public async Task<APIResponse<AddLogListModel>> AddList(AddLogListRequest request)
        {
            APIResponse<AddLogListModel> response = new APIResponse<AddLogListModel>();
            try
            {
               await _appLogInfoService.AddList(request.LogList);
                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Message = ex.Message;
                return response;
            }


        }

    }
}
