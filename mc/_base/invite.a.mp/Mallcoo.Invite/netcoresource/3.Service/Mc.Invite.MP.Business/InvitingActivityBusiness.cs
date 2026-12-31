﻿using Mc.Invite.Enum;
using Mc.Invite.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Util;
using Mc.Invite.AllAPIClient;

namespace Mc.Invite.MP.Business
{
    /// <summary>
    /// 邀请活动
    /// </summary>
    public class InvitingActivityBusiness
    {
        private static InvitingActivityRepository invitingActivityRepository => ServiceContainer.Resolve<InvitingActivityRepository>();

        private static AutoIncrementedRepository autoIncrementedRepository => ServiceContainer.Resolve<AutoIncrementedRepository>();

        /// <summary>
        /// 生成活动编码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<string> GenerateActivityNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("InvitingActivity", "ActivityNo", mallID);
        }

        /// <summary>
        /// 生成阶梯奖励规则编码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<string> GenerateInviteRewardRuleNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("InvitingActivity", "InviteRewardRuleNo", mallID);
        }

        public static async Task<InvitingActivity> GetInvitingActivityById(long mallId, long id)
        {
            return await invitingActivityRepository.GetAsync(e=> e.MallID == mallId && e.ID == id);
        }

        public static async Task Update(InvitingActivity model)
        {
            //await invitingActivityRepository.UpdateOneAsync(e=>e.ID == model.ID, model);

            await invitingActivityRepository.UpdateInvitingActivityAsync(model.ID, model);
        }

        public static async Task Insert(InvitingActivity model)
        {
            await invitingActivityRepository.InsertAsync(model);
        }


        public static async Task<Tuple<long,List<InvitingActivity>>> GeInvitingActivityList(long mallId, string name, InviteStatus? status, DateTime? startTime, DateTime? endTime, InviteActivityType? activityType, int pageIndex = 0, int pageSize = 10)
        {
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == mallId);
            if (activityType.HasValue)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType == activityType.Value));
            }
            else
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ActivityType == InviteActivityType.NomalInvite || e.ActivityType == InviteActivityType.WXInvite));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e=>e.Name.Contains(name)));
            }
            if (status.HasValue)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.Status == status));
            }
            if (startTime.HasValue)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.StartTime>=startTime));
            }
            if (endTime.HasValue)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.EndTime <= endTime));
            }
            if(pageIndex == 0)
            {
                var allList = await invitingActivityRepository.GetListAsync(filter, sort: Builders<InvitingActivity>.Sort.Descending(e => e.UpdateTime));
                return new Tuple<long, List<InvitingActivity>>(0,allList);
            }
            var count = await invitingActivityRepository.CountAsync(filter);
            var list = await invitingActivityRepository.GetListAsync(filter, sort: Builders<InvitingActivity>.Sort.Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<InvitingActivity>>(count,list);
        }

        public static async Task<bool> UpdateInvitingActivityStatus(InvitingActivity activity)
        {

           return await invitingActivityRepository.UpdateInvitingActivityAsync(activity.ID, Builders<InvitingActivity>.Update
                .Set(x => x.Status, activity.Status)
                .Set(e => e.UpdateTime, activity.UpdateTime)
                .Set(e => e.UpdatorID, activity.UpdatorID)
                .Set(e => e.Updator, activity.Updator));

            //var filter = InvitingActivityRepository.Filter.Where(e => e.ID == activity.ID);
            //var updator = Builders<InvitingActivity>.Update.Set(e=>e.Status, activity.Status).Set(e => e.UpdateTime, activity.UpdateTime)
            //    .Set(e => e.UpdatorID, activity.UpdatorID).Set(e => e.Updator, activity.Updator);
            //   return await invitingActivityRepository.FindOneAndUpdateAsync(filter, update: updator) !=null;

        }

        public  static async Task<bool> IsHasOnlineActivity(long mallID, long? id)
        {
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == mallID && e.Status == InviteStatus.OnLine);
            if (id.HasValue && id.Value > 0)
            {
                filter = Builders<InvitingActivity>.Filter.And(filter, Builders<InvitingActivity>.Filter.Where(e => e.ID != id));
            }

            return await invitingActivityRepository.ExistsAsync(filter);
        }

        public static async Task<bool> UpdateInvitingActivityOffline(long mallid , long id)
        {
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == mallid && e.ID != id && e.ActivityType != InviteActivityType.StudentInvite);
            var updator = Builders<InvitingActivity>.Update.Set(e => e.Status, InviteStatus.offLine);
            return await invitingActivityRepository.UpdateInvitingActivitysAsync(filter, updator) != null;
        }

        public static async Task<bool> UpdateStudentInvitingActivityOffline(long mallid, long id)
        {
            var filter = Builders<InvitingActivity>.Filter.Where(e => e.MallID == mallid && e.ID != id && e.ActivityType == InviteActivityType.StudentInvite);
            var updator = Builders<InvitingActivity>.Update.Set(e => e.Status, InviteStatus.offLine);
            return await invitingActivityRepository.UpdateInvitingActivitysAsync(filter, updator) != null;
        }


        /// <summary>
        /// 变更企业微信接口中的状态
        /// </summary>
        /// <param name="businessConfigId"></param>
        /// <param name="tuanIds"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> BusinessConfigUpdateStatus(long businessConfigId, long inviteId, long uid, string uname, int status)
        {
            try
            {
                var res = await EnterpriseAPIClient.GetInstance.BusinessConfigUpdateStatus(new AllAPIClient.Entity.BusinessConfigUpdateStatusRequest
                {
                    businessConfigId = businessConfigId,
                    status = status,
                    updator = uname,
                    updatorId = uid,
                    channelIdList = new List<long>() { inviteId }
                });
                if (res.Code == 1 && res.Data.bizCode == 1)
                {
                    return true;
                }
            }
            catch (Exception ex) { 
                return false;
            }

            return false;
        }
    }
}
