
using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Enum;
using MongoDB.Driver;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Repository.Invite
{
    public class InvitingRecordRepo
    {
        private static CustomBaseRepository_Mongo<InvitingRecord, long> invitingRecordRepository;
        public InvitingRecordRepo(CustomBaseRepository_Mongo<InvitingRecord, long> _invitingRecordRepository)
        {
            invitingRecordRepository = _invitingRecordRepository;
        }
        public async Task<List<InvitingRecord>> ListAsync(long mallID, long uid, long activityID, int pageIndex, int pageSize)
        {
            return await invitingRecordRepository.GetListAsync(o => o.MallID == mallID && o.InviteUID == uid && o.ActivityID == activityID, 
                sortExp: o => o.InviteTime, sortType: MallCoo.Framework.MongoDB.SortType.Descending,limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        public async Task<InvitingRecord> GetAsync(long mallID, long uid, string inviteNo)
        {
            return await invitingRecordRepository.GetAsync(o => o.MallID == mallID && o.InviteUID == uid && o.InviteNo == inviteNo);
        }

        public async Task<InvitingRecord> GetInviteMemberPlusWaitRewardRecordByUID(long mallID, long buid)
        {
            var list = await invitingRecordRepository.GetListAsync(o => o.MallID == mallID && o.BeInviteUID == buid && (o.RewardStatus == RewardStatus.WaitReward || o.RewardStatus == RewardStatus.NotReward) && o.InviteType == InviteRecordType.MemberPlue,
                sortExp: o => o.ID,sortType: MallCoo.Framework.MongoDB.SortType.Descending, limit: 1, skip: 0);
            if (list != null && list.Count > 0)
            {
                return list[0];
            }
            return null;
        }

        public async Task<bool> ExistsAsync(Expression<Func<InvitingRecord, bool>> filterExp)
        {
            return await invitingRecordRepository.ExistsAsync(filterExp);
        }

        public async Task<InvitingRecord> FindOneAndUpdateAsync(Expression<Func<InvitingRecord, bool>> filter, InvitingRecord inviteRecord, bool v = false)
        {
           return await invitingRecordRepository.FindOneAndUpdateAsync(filter, inviteRecord, v);
        }

        public async Task UpdateOneAsync(Expression<Func<InvitingRecord, bool>> filter, InvitingRecord inviteRecord)
        {
            await invitingRecordRepository.UpdateOneAsync(filter, inviteRecord);
        }

        public async Task<InvitingRecord> GetAsync(Expression<Func<InvitingRecord, bool>> filter)
        {
            return await invitingRecordRepository.GetAsync(filter);
        }

        public async Task<List<InvitingRecord>> GetListAsync(Expression<Func<InvitingRecord, bool>> filter, ReadPreference readPreference)
        {
            return await invitingRecordRepository.GetListAsync(filter,readPreference: readPreference);
        }

        public async Task<long> CountAsync(Expression<Func<InvitingRecord, bool>> filter, ReadPreference readPreference)
        {
            return await invitingRecordRepository.CountAsync(filter, readPreference: readPreference);
        }
    }
}
