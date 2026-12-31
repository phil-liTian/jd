using Mc.Custom.ClientApp.Service;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel.LYH;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class LYHController : BaseApiController
    {
        private LYHService lyhService => new LYHService();

        [HttpPost]
        public async Task<CouponRebateResponse> GetCouponRebateConfig(CouponRebateRequest request)
        {
            return await lyhService.GetCouponRebateConfig(request);
        }

    }
}
