using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class PosSalesVerifyController : BaseApiController
    {
        /// <summary>
        /// 商场小票 POS 预验（后台客服台/拍照登记用）。不落快照；猫管家代传不调用本接口，验真在审核通过时执行。
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit, PermissionList.CsTicketBonusEdit)]
        public async Task<PosSalesVerifyCheckResponse> Check(PosSalesVerifyCheckRequest request)
        {
            return await PosSalesVerifyService.Check(request);
        }
    }
}
