using Mc.MPUserIdentity.AuthService.HostCore.Filters;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostCore.Controllers
{
    public class PlatformController : BaseApiController
    {
        private static MallShopService msSer = new MallShopService();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<PlatformModel> GetInfo(long? shopId, long? mallId, long? mgroupId = null)
        {
            ResponseModel<PlatformModel> result = new ResponseModel<PlatformModel>();
            result.Data = msSer.GetPlatform(shopId, mallId, mgroupId);
            return result;
        }
    }
}
