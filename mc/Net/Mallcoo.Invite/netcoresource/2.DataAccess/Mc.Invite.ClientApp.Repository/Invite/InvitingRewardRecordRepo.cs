using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.Entity;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Repository.Invite
{
    public class InvitingRewardRecordRepo
    {

        private static CustomBaseRepository_Mongo<InvitingRewardRecord, long> invitingRewardRecordRepository;
        public InvitingRewardRecordRepo(CustomBaseRepository_Mongo<InvitingRewardRecord, long> _invitingRewardRecordRepository)
        {
            invitingRewardRecordRepository = _invitingRewardRecordRepository;
        }


        /// <summary>
        /// 获取邀请奖励列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="activityID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<InvitingRewardRecord>> ListAsync(long mallID, long uid, long activityID, int pageIndex, int pageSize, bool isBeInvite = false)
        {
            var filter = CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Filter.Where(o => o.MallID == mallID && o.UID == uid && o.ActivityID == activityID && o.IsBeInviteRecord == isBeInvite);
            var sort = CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Sort.Descending(o => o.RewardTime);
            return await invitingRewardRecordRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        public async Task<List<InvitingRewardRecord>> ListAsync(long mallID, long uid, long? activityID, RewardType? type, int pageIndex, int pageSize, bool isBeInvite = false)
        {
            var filter = CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Filter.Where(o => o.MallID == mallID && o.UID == uid && o.IsBeInviteRecord == isBeInvite);
            if (activityID.HasValue)
            {
                filter = CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Filter.And(filter, CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Filter.Where(o => o.ActivityID == activityID.Value));
            }
            if (type.HasValue)
            {
                filter = CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Filter.And(filter, CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Filter.Where(o => o.Type == type.Value));
            }
            var sort = CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Sort.Descending(o => o.RewardTime);
            return await invitingRewardRecordRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        /// <summary>
        /// 获取邀请奖励
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="inviteNo"></param>
        /// <returns></returns>
        public async Task<List<InvitingRewardRecord>> GetAsync(long mallID, long uid, string inviteNo, bool isBeInvite = false)
        {
            var filter = CustomBaseRepository_Mongo<InvitingRewardRecord, long>.Filter.Where(o => o.MallID == mallID && o.UID == uid && o.InviteNo == inviteNo && o.IsBeInviteRecord == isBeInvite);
            return await invitingRewardRecordRepository.GetListAsync(filter, limit: 0);
        }

        public async Task InsertAsync(InvitingRewardRecord invitingRewardRecord)
        {
            await invitingRewardRecordRepository.InsertAsync(invitingRewardRecord);
        }
    }
}
