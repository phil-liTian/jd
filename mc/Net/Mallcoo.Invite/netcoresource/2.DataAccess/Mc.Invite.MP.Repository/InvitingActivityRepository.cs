using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.Entity.Invite;
using MongoDB.Driver;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MP.Repository
{
    public class InvitingActivityRepository
    {

        private static CustomBaseRepository_Mongo<InvitingActivity, long> invitingActivityRepository;
        public InvitingActivityRepository(CustomBaseRepository_Mongo<InvitingActivity, long> _invitingActivityRepository)
        {
            invitingActivityRepository = _invitingActivityRepository;
        }

        public async Task<long> CountAsync(FilterDefinition<InvitingActivity> filter)
        {
            return await invitingActivityRepository.CountAsync(filter);
        }

        public async Task<bool> ExistsAsync(FilterDefinition<InvitingActivity> filter)
        {
           return await invitingActivityRepository.ExistsAsync(filter);
        }

        public async Task<InvitingActivity> GetAsync(Expression<Func<InvitingActivity, bool>> filter)
        {
            return await invitingActivityRepository.GetAsync(filter);
        }

        public async Task<List<InvitingActivity>> GetListAsync(FilterDefinition<InvitingActivity> filter, SortDefinition<InvitingActivity> sort)
        {
            return await invitingActivityRepository.GetListAsync(filter, sort: sort);
        }

        public async Task<List<InvitingActivity>> GetListAsync(FilterDefinition<InvitingActivity> filter,
            SortDefinition<InvitingActivity> sort, int limit, int skip)
        {
            return await invitingActivityRepository.GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        public async  Task InsertAsync(InvitingActivity model)
        {
            await invitingActivityRepository.InsertAsync(model);
        }

        /// <summary>
        /// 更新邀请活动
        /// </summary>
        /// <param name="id"></param>
        /// <param name="invite"></param>
        /// <returns></returns>
        //[BzLogAdviceAsync(
        //    BzType = 42,
        //    ConnName = "MongoDB_SP_Mall",
        //    DBName = "SP_Custom",
        //    EntityName = "Mc.Invite.Entity.Invite.InvitingActivity")]
        public async Task<bool> UpdateInvitingActivityAsync(long id, InvitingActivity update)
        {
            return await invitingActivityRepository.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }
        /// <summary>
        /// 更新邀请活动状态
        /// </summary>
        /// <param name = "id" ></ param >
        /// < param name="invite"></param>
        /// <returns></returns>
        //[BzLogAdviceAsync(
        //    BzType = 42,
        //    ConnName = "MongoDB_SP_Mall",
        //    DBName = "SP_Custom",
        //    EntityName = "Mc.Invite.Entity.Invite.InvitingActivity")]
        public async Task<bool> UpdateInvitingActivityAsync(long id, UpdateDefinition<InvitingActivity> update)
        {
            return await invitingActivityRepository.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }

        public async Task<UpdateResult> UpdateInvitingActivitysAsync(FilterDefinition<InvitingActivity> filter, UpdateDefinition<InvitingActivity> updator)
        {
            return await invitingActivityRepository.UpdateManyAsync(filter, update: updator);
        }
    }
}
