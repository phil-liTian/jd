using Mc.Invite.ClientApp.Service;
using Mc.Invite.ClientApp.Service.ContractModel;
using Mc.Invite.ClientApp.Service.ContractModel.Invite;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Invite.ClientApp.API.HostCore.Controllers
{
    public class InviteController : BaseApiController
    {
        /// <summary>
        /// 注册邀新成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> SBSHGCInviteSuccess(InvitSuccessRequest request)
        {
            request.CreateTime = DateTime.Now;
            request.ApplyTime = DateTime.Now;
            return await InviteService.SBSHGCInviteSuccess(request);
        }


        /// <summary>
        /// 学生邀新成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> StudentInviteSuccess(StudentInvitSuccessRequest request)
        {
            return await InviteService.StudentInviteSuccess(request);
        }

    }
}
