
using Mc.Invite.BaseRepository.Mongo;
using Mc.Invite.Entity.Invite;
using Mc.Invite.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Repository.Invite
{
    public class InvitingRecordRepo : CustomBaseRepository_Mongo<InvitingRecord, long>
    {
        public async Task<List<InvitingRecord>> ListAsync(long mallID, long uid, long activityID, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.InviteUID == uid && o.ActivityID == activityID);
            var sort = Sort.Descending(o => o.InviteTime);
            return await base.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        public async Task<InvitingRecord> GetAsync(long mallID, long uid, string inviteNo)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.InviteUID == uid && o.InviteNo == inviteNo);
            return await base.GetAsync(filter);
        }

        public async Task<InvitingRecord> GetInviteMemberPlusWaitRewardRecordByUID(long mallID, long buid)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.BeInviteUID == buid && (o.RewardStatus == RewardStatus.WaitReward || o.RewardStatus == RewardStatus.NotReward) && o.InviteType == InviteRecordType.MemberPlue);
            var sort = Sort.Descending(o => o.ID);
            var list = await base.GetListAsync(filter, sort: sort, limit: 1, skip: 0);
            if (list != null && list.Count > 0)
            {
                return list[0];
            }
            return null;
            //return await base.GetAsync(filter);
        }

    }
}
