using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Activity;
using Mc.Custom.ClientApp.Service.ContractModel.Invite;
using Mc.Custom.ClientApp.Service.ContractModel.XYTGH;
using Mc.Custom.Entity;
using Mc.Custom.Util;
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

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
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

        //test
        [HttpPost]
        //[CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> SBSHGCInviteSuccess(InvitSuccessRequest request)
        {
            //request.UID = UID;
            request.CreateTime = DateTime.Now;
            request.ApplyTime = DateTime.Now;
            return await InviteService.SBSHGCInviteSuccess(request);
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
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> InviteMemberPlueSuccess(InvitSuccessRequest request)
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
        /// 刷新兴业太古汇活动Id 99 的邀请数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<object>> XYTGHFlush()
        {
            long mallId = 11131;
            long activityId = 99;
            DateTime time = new DateTime(2020, 12, 23, 23, 59, 59);
            List<string> record = new List<string>();
            //检查对应的活动是否有效
            var inviteActivity = await InviteService.GetInvitingActivity(mallId, activityId);
            if (inviteActivity == null)
            {
                return new Service.ContractModel.ResponseModel<object>() { Code = 0, Message = "活动已失效" };
            }
            //获取邀请记录
            var inviteRecords = await InviteService.GetInviteWaitRewardRecord(mallId, activityId, time);
            foreach (var inviteRecord in inviteRecords)
            {
                #region 邀请
                if (inviteRecord == null)
                {
                    continue;
                }
                //被邀请人是否在指定时间有升级记录
                var upRecord = await MallCardService.GetLastMallCardGradeChange(o => o.UID == inviteRecord.BeInviteUID && o.OldMallCardTypeID == 3066 && o.GradeChangeTime > inviteActivity.StartTime && o.GradeChangeTime <= time);
                if (upRecord.Code == 1)
                {
                    record.Add(inviteRecord.InviteTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    //continue;
                    //发放奖励
                    await InviteService.InviteSendRewardAndSaveToRewardRecord(inviteRecord, inviteActivity);
                }
                #endregion
            }
            return new Service.ContractModel.ResponseModel<object>() { Data = record };
        }
    }
}
