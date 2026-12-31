using Mc.Invite.ClientApp.API.Ext;
using Mc.Invite.ClientApp.API.HostCore.Util;
using Mc.Invite.ClientApp.Service;
using Mc.Invite.ClientApp.Service.ContractModel;
using Mc.Invite.ClientApp.Service.ContractModel.Invite;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Util;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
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

        #region 普通邀新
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
        #endregion

        #region 学生邀新

        /// <summary>
        /// 邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<InvitedHistoryResponse> GetStudentInvitedHistory(InvitedHistoryRequest request)
        {
            request.UID = UID;
            request.ActivityType = Enum.InviteActivityType.StudentInvite;
            return await InviteService.GetInvitedHistory(request);
        }

        /// <summary>
        /// 获取活动 及 邀请人的信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActivityInvitedUserResponse> GetStudentActivityAndInvitedUser(InvitedUserRequest request)
        {
            request.ActivityType = Enum.InviteActivityType.StudentInvite;
            return await InviteService.GetActivityAndInvitedUser(request);
        }

        /// <summary>
        /// 获取当前生效的邀请活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvitingActivityResponse> GetStudentInvitingActivity(InvitingActivityRequest request)
        {
            request.ActivityType = Enum.InviteActivityType.StudentInvite;
            return await InviteService.GetInvitingActivity(request);
        }
        /// <summary>
        /// 获取当前生效的邀请活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvitingActivityResponse> GetStudentInvitingActivityByOnLine(InvitingActivityRequest request)
        {
            request.ActivityType = Enum.InviteActivityType.StudentInvite;
            return await InviteService.GetInvitingActivityByOnLine(request);
        }
        #endregion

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


        #region 迁移customv1.api 接口

        /// <summary>
        ///  获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)
        {
            request.UID = UID;
            return await InviteService.GetUserAndMallCard(request);
        }
        #endregion
    }
}
