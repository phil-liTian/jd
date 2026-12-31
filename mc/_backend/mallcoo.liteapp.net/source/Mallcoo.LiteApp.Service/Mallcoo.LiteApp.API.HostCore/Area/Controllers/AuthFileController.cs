using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;


namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("AuthFile")]
    public class AuthFileController : ApiControllerBase
    {
        /// <summary>
        /// 
        /// </summary>
        private AuthFileService _authFileService;


        public AuthFileController()
        {
            _authFileService=  new AuthFileService();
        }

        [HttpPost]
        [Route("GetAuthFile")]
        public async Task<APIResponse<AuthFileModel>> AcquireAuthFile(GetAuthFileRequest request)
        {
            APIResponse<AuthFileModel> response = new APIResponse<AuthFileModel>();
            try
            {
            
                var authFile = await _authFileService.AcquireAuthFile(request.Name);

                var fileDto = ModelConverter.ConvertObject<AuthFile, AuthFileModel>(authFile);
                response.Data = fileDto;

                return response;
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Error;
                response.Data = new AuthFileModel();
                response.Data.Name = ex.ToString();
                return response;
            }


        }

    }
}
