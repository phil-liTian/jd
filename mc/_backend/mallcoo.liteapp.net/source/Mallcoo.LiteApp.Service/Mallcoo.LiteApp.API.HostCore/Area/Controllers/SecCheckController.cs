using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("SecCheck")]
    public class SecCheckController : ApiControllerBase
    {
        private SecCheckService secCheckService;
        
        public SecCheckController()
        {
            secCheckService = new SecCheckService();
        }

        [HttpPost]
        [Route("ImgSecCheck")]
        public async Task<APIResponse<ImgSecCheckModel>> ImgSecCheck(ImgSecCheckRequest request)
        {
            var response = new APIResponse<ImgSecCheckModel>();
            try
            {
                await secCheckService.CheckImg(request.MallId, request.AppId, request.ImageUrl);
                response.Message = SecCheckResult.Normal.GetDesc();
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
        [Route("MsgSecCheck")]
        public async Task<APIResponse<MsgSecCheckModel>> MsgSecCheck(MsgSecCheckRequest request)
        {
            var response = new APIResponse<MsgSecCheckModel>();
            try
            {
                await secCheckService.CheckMsg(request.MallId,  request.AppId, request.MsgContent);
                response.Message= SecCheckResult.Normal.GetDesc();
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
