using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 大悦春风里
    /// </summary>
    public class DYCFLController : BaseApiController
    {
        private DYCFLService dycflService => new DYCFLService();

        [HttpPost]
        public async Task<TicketActivityResponse> GetTicketActivityInfo(DYCFLTicketActivityRequest request)
        {
            //request.UID = UID;
            return await dycflService.GetTicketActivityInfo(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<TicketActivityResponse> ConfirmationTicket(DYCFLTicketActivityRequest request)
        {
            request.UID = UID;
            return await dycflService.ConfirmationTicket(request);
        }
    }
}
