using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CSJM;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 长沙金茂览秀城  缤纷金茂
    /// </summary>
    public class CSJMController : BaseApiController
    {
        private CSJMService csjmService => new CSJMService();

        [HttpPost]
        public async Task<ShopListResponse> GetShopList(ShopListRequest request)
        {
            return await csjmService.GetShopList(request);
        }

        /// <summary>
        /// 查询会员升级信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<UpConditionInfoEntity>> GetUpConditionInfo(GetUpConditionInfoRequest request)
        {
            request.UserID = UID;
            return await GetResult(CSJMService.GetUpConditionInfo, request);
        }
    }
}
