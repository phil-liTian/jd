using Mc.Invite.ClientApp.API.HostCore.Filter;
using Mc.Invite.ClientApp.API.HostCore.Util;
using Mc.Invite.ClientApp.Service;
using Mc.Invite.ClientApp.Service.ContractModel;
using Mc.Invite.ClientApp.Service.ContractModel.Invite;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Invite.ClientApp.API.HostCore.Controllers
{
    public class InviteController : BaseApiController
    {
        /// <summary>
        /// 邀请奖励记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<InviteRewardRecordResponse> GetRewardRecord(InviteRewardRecordRequest request)
        {
            request.UID = UID;
            return await InviteService.GetInviteRewardRecord(request);
        }

        /// <summary>
        /// 注册邀新成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<ResponseModel<string>> SBSHGCInviteSuccess(InvitSuccessRequest request)
        {
            //request.UID = UID;
            request.CreateTime = DateTime.Now;
            request.ApplyTime = DateTime.Now;
            return await InviteService.SBSHGCInviteSuccess(request);
        }

        /// <summary>
        /// 企微邀新成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> WeChatInviteSuccess(WeChatInvitSuccessRequest request)
        {
            request.UID = UID;
            return await InviteService.WeChatInviteSuccess(request);
        }

        /// <summary>
        /// 被邀请奖励记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<InviteRewardRecordResponse> GetBeInviteRewardRecord(InviteRewardRecordRequest request)
        {
            request.UID = UID;
            return await InviteService.GetBeInviteRewardRecord(request);
        }
        /// <summary>
        /// 邀请付费会员 成功逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Invite.ClientApp.Service.ContractModel.ResponseModel<string>> InviteMemberPlueSuccess(InvitSuccessRequest request)
        {
            return await InviteService.InviteMemberPlueSuccess(request);
        }
        /// <summary>
        /// 获取邀请人的信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvitedUserResponse> GetInvitedUser(InvitedUserRequest request)
        {
            return await InviteService.GetInvitedUser(request);
        }

        /// <summary>
        /// 获取活动 及 邀请人的信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActivityInvitedUserResponse> GetActivityAndInvitedUser(InvitedUserRequest request)
        {
            return await InviteService.GetActivityAndInvitedUser(request);
        }

        /// <summary>
        /// 获取当前生效的邀请活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvitingActivityResponse> GetInvitingActivity(InvitingActivityRequest request)
        {
            return await InviteService.GetInvitingActivity(request);
        }
        /// <summary>
        /// 获取当前生效的邀请活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvitingActivityResponse> GetInvitingActivityByOnLine(InvitingActivityRequest request)
        {
            return await InviteService.GetInvitingActivityByOnLine(request);
        }
        /// <summary>
        /// 邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<InvitedHistoryResponse> GetInvitedHistory(InvitedHistoryRequest request)
        {
            request.UID = UID;
            return await InviteService.GetInvitedHistory(request);
        }

        #region  消息中心2.0
        /// <summary>
        /// 写入订阅授权的Id
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<bool>> AuthApply(AuthApplyRequest request)
        {
            request.UID = UID;
            return await InviteService.AuthApply(request);
        }
        #endregion


        #region 补发券
        /// <summary>
        /// 补发券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> ReissueCoupon(AuthApplyRequest request)
        {
            return await InviteService.ReissueCoupon(request);
        }

        #endregion  补发券
    }
}
