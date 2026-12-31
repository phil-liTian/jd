
using Mc.Invite.Enum;
using Mc.Invite.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Invite.Entity.Invite;
using MongoDB.Repository;

namespace Mc.Invite.MP.Business
{
    /// <summary>
    /// 邀请记录
    /// </summary>
    public class InvitingRecordBusiness
    {
        private static InvitingRecordRepository invitingRecordRepository => RepositoryContainer.Resolve<InvitingRecordRepository>();

        private static InvitingRewardLogRepository invitingRewardLogRepository => RepositoryContainer.Resolve<InvitingRewardLogRepository>();

        public static async Task<Tuple<long, List<InvitingRecord>>> GeInvitingRecordList(long mallId, string name, RewardStatus? status, long? iuid, string imobile, int? inviteType, long? iid, DateTime? startDate = null, DateTime? endDate = null, int pageIndex = 0, int pageSize = 10)
        {
            var filter = InvitingRecordRepository.Filter.Where(e => e.MallID == mallId);
            if (!string.IsNullOrEmpty(name))
            {
                filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.ActivityName.Contains(name)));
            }
            if (status.HasValue)
            {
                filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.RewardStatus == status));
            }
            if (iuid.HasValue && iuid.Value > 0)
            {
                filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.InviteUID == iuid));
            }
            if (!string.IsNullOrEmpty(imobile))
            {
                filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.InviteMobile.Contains(imobile)));
            }
            if (inviteType.HasValue && inviteType.Value > 0)
            {
                if (inviteType.Value == 4)
                {
                    filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.InviteType == InviteRecordType.WXInvite));
                }
                else
                {
                    filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.InviteType != InviteRecordType.WXInvite));

                }
            }

            if (iid.HasValue && iid.Value > 0)
            {
                filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.ActivityID == iid));
            }
            if (startDate.HasValue)
            {
                filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.InviteTime >= startDate.Value.Date));
            }
            if (endDate.HasValue)
            {
                filter = InvitingRecordRepository.Filter.And(filter, InvitingRecordRepository.Filter.Where(e => e.InviteTime < endDate.Value.Date.AddDays(1)));
            }
            if (pageIndex == 0)
            {
                var allList = await invitingRecordRepository.GetListAsync(filter, sort: InvitingRecordRepository.Sort.Descending(e => e.ID));
                return new Tuple<long, List<InvitingRecord>>(0, allList);
            }
            var count = await invitingRecordRepository.CountAsync(filter);
            var list = await invitingRecordRepository.GetListAsync(filter, sort: InvitingRecordRepository.Sort.Descending(e => e.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<InvitingRecord>>(count, list);
        }

        public static async Task<InvitingRecord> GetInvitingRecordByID(long mallId, long id)
        {
            return await invitingRecordRepository.GetAsync(e => e.MallID == mallId && e.ID == id);
        }

        public static async Task UpdateInviteRecordAsync(InvitingRecord report)
        {
            await invitingRecordRepository.UpdateOneAsync(o => o.MallID == report.MallID && o.ID == report.ID, report);
        }

        public static async Task<InvitingRewardLog> GetInvitingRewardLogByRID(long rid)
        {
            var list = await invitingRewardLogRepository.GetListAsync(e => e.RecordIDList.Contains(rid));

            return await invitingRewardLogRepository.GetAsync(e => e.RecordIDList.Contains(rid));
        }
        //重写一个获取logs的方法；
        public static async Task<List<InvitingRewardLog>> GetInvitingRewardLogsByRID(long mallId, long rid)
        {
            var list = await invitingRewardLogRepository.GetListAsync(e => e.MallID == mallId && e.RecordIDList.Contains(rid));
            return list;
        }
    }
}
