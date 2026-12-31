using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Gyhgy;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class GYHGYUserAuthController : BaseApiController
    {
        private BLService bLService => new BLService();

        [HttpPost]
        public async Task<FocusPhotoResposeModel> FocusPhotoRepository(FocusPhotoRequestModel model)
        {
            return await bLService.FocusPhotoRepository(model.MallID, UID);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<GetMallFaceByUserIDResponse> GetMallFaceByUserID(GetMallFaceByUserIDRequest request)
        {
            request.UserID = UID;
            return await bLService.GetMallFaceByUserID(request);
        }
    }

}