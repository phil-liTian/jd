using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WanDaSquares;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{

    public class NJWanDaSquaresController : BaseController<WanDaSquareService>
    {
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<WanDaSquaresAuthorizationToPayPointsResponse>> QueryMemberInfoAndAuthorizationToPayPoints(WanDaSquaresAuthorizationToPayPointsRequest request)
        {
            request.UID = UID;
            return await GetResult(WanDaSquareService.QueryMemberInfoAndAuthorizationToPayPoints, request);
        }
    }
}
