using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.LKF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class LKFController : BaseApiController
    {
        public async Task<QueryConsumeResponse> QueryConsume(QueryConsumeRequest request)
        {
            return await LKFService.QueryConsume(request);
        }

        public async Task<EntityCouponResponse> QueryEntityCoupon(EntityCouponRequest request)
        {
            return await LKFService.EntityCoupon(request);
        }
    }
}
