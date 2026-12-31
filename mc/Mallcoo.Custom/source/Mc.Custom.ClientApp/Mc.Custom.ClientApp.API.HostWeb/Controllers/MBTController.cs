using Mc.Custom.ClientApp.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class MBTController : BaseApiController
    {
        [HttpPost]
        public async Task<Service.ContractModel.MBT.MBTCouponListResponse> GetCouponList(Service.ContractModel.MBT.MBTCouponListRequest request)
        {
            CouponService couponService = new CouponService();
            return await couponService.GetMBTCouponList(request);
        }
    }
}
