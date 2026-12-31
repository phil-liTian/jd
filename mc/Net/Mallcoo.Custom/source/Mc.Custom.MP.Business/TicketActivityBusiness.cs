using Mc.Custom.Entity.DYCFL;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Custom.Entity;
using MongoDB.Repository;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 券活动
    /// </summary>
    public class TicketActivityBusiness
    {
        private static TicketActivityRepository ticketActivityRepository => RepositoryContainer.Resolve<TicketActivityRepository>();

        private static AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        /// <summary>
        /// 生成活动编码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<string> GenerateActivityNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("TicketActivity", "ActivityNo", mallID);
        }

        ///// <summary>
        ///// 生成阶梯奖励规则编码
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <returns></returns>
        //public static async Task<string> GenerateInviteRewardRuleNo(long mallID)
        //{
        //    return await autoIncrementedRepository.GetSerialNumberWidthMallID("TicketActivity", "InviteRewardRuleNo", mallID);
        //}

        public static async Task<TicketActivity> GetInvitingActivityById(long id)
        {
            return await ticketActivityRepository.GetAsync(e=>e.ID == id);
        }

        public static async Task Update(TicketActivity model)
        {
            await ticketActivityRepository.UpdateOneAsync(e=>e.ID == model.ID, model);
        }

        public static async Task Insert(TicketActivity model)
        {
            await ticketActivityRepository.InsertAsync(model);
        }


        public static async Task<Tuple<long,List<TicketActivity>>> GeInvitingActivityList(long mallId, string name, InviteStatus? status, DateTime? startTime, DateTime? endTime, int pageIndex = 0, int pageSize = 10, InviteActivityType activityType = 0)
        {
            var filter = TicketActivityRepository.Filter.Where(e => e.MallID == mallId);
            if (!string.IsNullOrEmpty(name))
            {
                filter = TicketActivityRepository.Filter.And(filter, TicketActivityRepository.Filter.Where(e=>e.Name.Contains(name)));
            }
            if (status.HasValue)
            {
                filter = TicketActivityRepository.Filter.And(filter, TicketActivityRepository.Filter.Where(e => e.Status == status));
            }
            if (startTime.HasValue)
            {
                filter = TicketActivityRepository.Filter.And(filter, TicketActivityRepository.Filter.Where(e => e.StartTime>=startTime));
            }
            if (endTime.HasValue)
            {
                filter = TicketActivityRepository.Filter.And(filter, TicketActivityRepository.Filter.Where(e => e.EndTime <= endTime));
            }
            if(pageIndex == 0)
            {
                var allList = await ticketActivityRepository.GetListAsync(filter, sort: TicketActivityRepository.Sort.Descending(e => e.Status).Descending(e => e.UpdateTime));
                return new Tuple<long, List<TicketActivity>>(0,allList);
            }
            var count = await ticketActivityRepository.CountAsync(filter);
            var list = await ticketActivityRepository.GetListAsync(filter, sort: TicketActivityRepository.Sort.Descending(e => e.Status).Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<TicketActivity>>(count,list);
        }

        public static async Task<bool> UpdateInvitingActivityStatus(TicketActivity activity)
        {
            var filter = TicketActivityRepository.Filter.Where(e => e.ID == activity.ID);
            var updator = Builders<TicketActivity>.Update.Set(e=>e.Status, activity.Status).Set(e => e.UpdateTime, activity.UpdateTime)
                .Set(e => e.UpdatorID, activity.UpdatorID).Set(e => e.Updator, activity.Updator);
               return await ticketActivityRepository.FindOneAndUpdateAsync(filter, update: updator) !=null;
        }

        public  static async Task<bool> IsHasOnlineActivity(long mallID, long? id)
        {
            var filter = TicketActivityRepository.Filter.Where(e => e.MallID == mallID && e.Status == InviteStatus.OnLine);
            if (id.HasValue && id.Value > 0)
            {
                filter = TicketActivityRepository.Filter.And(filter, TicketActivityRepository.Filter.Where(e => e.ID != id));
            }

            return await ticketActivityRepository.ExistsAsync(filter);
        }

        public static async Task<bool> UpdateInvitingActivityOffline(long mallid , long id)
        {
            var filter = TicketActivityRepository.Filter.Where(e => e.MallID == mallid && e.ID != id);
            var updator = Builders<TicketActivity>.Update.Set(e => e.Status, InviteStatus.offLine);
            return await ticketActivityRepository.UpdateManyAsync(filter, update: updator) != null;
        }
    }
}
