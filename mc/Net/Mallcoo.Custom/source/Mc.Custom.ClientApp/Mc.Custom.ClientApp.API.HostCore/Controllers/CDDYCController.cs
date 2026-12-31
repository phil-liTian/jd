using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CDDYCController : BaseApiController
    {
        private CDDYCService cddycService => new CDDYCService();


        #region 成都大悦城 积分抵现
        [HttpPost]
        [CheckUserToken]
        public async Task<GetQRCodeResponse> GetQRCode(GetQRCodeRequest request)
        {
            request.UID = UID;
            var res = await cddycService.GetQRCode(request);
            return res;
        }

        #endregion
    }
}
