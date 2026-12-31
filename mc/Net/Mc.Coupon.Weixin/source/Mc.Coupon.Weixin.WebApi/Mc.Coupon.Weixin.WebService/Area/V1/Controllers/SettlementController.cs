using Mc.Coupon.Weixin.WebApi.Service.V1;
using Mc.Coupon.Weixin.WebService.Controllers;
using Mc.Settlement.Service.ContractModel;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebService.Area.V1.Controllers
{
    [RoutePrefix("Settlement")]
    public class SettlementController : BaseController
    {
        OccupyOrderService service = new OccupyOrderService();

        /// <summary>
        /// 清结算反查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Check")]
        public async Task<CheckTransactionStatusResponse> SettlementCheck(CheckTransactionStatusRequest request)
        {
            return await service.SettlementCheck(request);
        }
    }
}
