using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.YYWL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 北京远洋未来
    /// </summary>
    public class YYWLController : BaseApiController
    {

        #region 实名认证
        [HttpPost]
        [CheckUserToken]
        public async Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {
            request.UID = UID;
            var res = await YYWLService.GetIdCheck(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<RealNameResponse> IdCheckPass(RealNameRequest request)
        {
            request.UID = UID;
            return await YYWLService.IdCheckPass(request);
        }
        #endregion

    }
}
