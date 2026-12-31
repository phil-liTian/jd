using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("WxMiniAppBehavier")]
    public class WxMiniAppBehavierController : ApiControllerBase
    {
        private WxMiniAppBehavierService _behavierService;

        public WxMiniAppBehavierController()
        {
            _behavierService =  new WxMiniAppBehavierService();
        }

        [HttpPost]
        [Route("AddBehavierList")]
        public async Task<APIResponse<AddBehavierListModel>> AddList(AddBehavierListRequest request)
        {
            APIResponse<AddBehavierListModel> response = new APIResponse<AddBehavierListModel>();
            try
            {
                await _behavierService.AddList(request.BehavierList);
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
