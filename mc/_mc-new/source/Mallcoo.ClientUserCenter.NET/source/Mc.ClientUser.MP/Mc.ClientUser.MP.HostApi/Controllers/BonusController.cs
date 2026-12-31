using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
	[CheckMaint("XTSCOMS")]
	[MallPermission]
	public class BonusController : BaseApiController
	{
        /// <summary>
        /// 调整积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.BonusHistoryUserEdit, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> DoUserBonusAdd(DoUserBonusAddRequest request)
        {
            return await BonusService.DoUserBonusAdd(request, this.CurrentCMSUser);
        }
    }
}