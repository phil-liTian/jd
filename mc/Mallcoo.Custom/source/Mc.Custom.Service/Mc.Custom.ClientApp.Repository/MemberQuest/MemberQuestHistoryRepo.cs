using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MemberQuest;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.MemberQuest
{
    public class MemberQuestHistoryRepo : CustomBaseRepository_Mongo<MemberQuestHistory, long>
    {
        public async Task<MemberQuestHistory> GetAsync(long mallID, long uid, long questId)
        {
            return await base.GetAsync(o => o.MallID == mallID && o.UID == uid && o.QuestID == questId);
        }

        public async Task<List<MemberQuestHistory>> GetListAsync(long mallID, long? uid, long? questId)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.UID == uid));
            }
            if (questId.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.QuestID == questId));
            }
            return await base.GetListAsync(filter);
        }

        public async Task<List<MemberQuestHistory>> GetListAsync(long mallID, long uid, IEnumerable<long> questIds)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == uid && questIds.Contains(o.QuestID));
            return await base.GetListAsync(filter);
        }

        public async Task QuestClear(long mallID, long uid, long ruleID, MemberQuestHistory memberQuestHistory)
        {
            memberQuestHistory.LastClearTime = DateTime.Now;
            if (memberQuestHistory.ID == -1)
            {
                memberQuestHistory.ClearCount = 1;
                if (memberQuestHistory.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
                {
                    memberQuestHistory.CycleClearCount = 1;
                }
                await base.InsertAsync(memberQuestHistory);
            }
            else
            {
                var updater = Builders<MemberQuestHistory>.Update.Set(o => o.ClearCount, memberQuestHistory.ClearCount + 1).Set(o => o.LastClearTime, DateTime.Now);
                if (memberQuestHistory.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
                {
                    updater = updater.Set(o => o.CycleClearCount, memberQuestHistory.CycleClearCount + 1);
                }
                await base.FindOneAndUpdateAsync(Filter.Where(o => o.MallID == mallID && o.UID == uid && o.RuleID == ruleID), updater);
            }
        }

        public async Task Save(MemberQuestHistory memberQuestHistory, bool isClear = true)
        {
            if (isClear == true)
            {
                memberQuestHistory.LastClearTime = DateTime.Now;
            }
            if (memberQuestHistory.ID == -1)
            {
                await base.InsertAsync(memberQuestHistory);
            }
            else
            {
                var updater = Builders<MemberQuestHistory>.Update
                    .Set(o => o.ClearCount, memberQuestHistory.ClearCount)
                    .Set(o => o.LastClearTime, memberQuestHistory.LastClearTime)
                    .Set(o => o.Amount, memberQuestHistory.Amount)
                    .Set(o => o.AmountTotal, memberQuestHistory.AmountTotal)
                    .Set(o => o.ConsumeNum, memberQuestHistory.ConsumeNum)
                    .Set(o => o.ConsumeNumTotal, memberQuestHistory.ConsumeNumTotal)
                    .Set(o => o.LastConsumeTime, memberQuestHistory.LastConsumeTime)
                    .Set(o => o.LastIMSActiveTime, memberQuestHistory.LastIMSActiveTime);
                if (memberQuestHistory.QuestType == Enum.MemberQuest.MemberQuestType.Cycle)
                {
                    updater = updater.Set(o => o.CycleClearCount, memberQuestHistory.CycleClearCount);
                }
                await base.FindOneAndUpdateAsync(Filter.Where(o => o.ID == memberQuestHistory.ID && o.MallID == memberQuestHistory.MallID && o.UID == memberQuestHistory.UID), updater);
            }
        }

        public async Task ClearQuestClearHistoryByDate(List<long> cycleClearIds, DateTime targetDate)
        {
            await UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.IMSActiveNum && o.LastClearTime < targetDate, update: Update
                    .Set(o => o.CycleClearCount, 0)
                    .Set(o => o.IMSActiveNum, 0));
            await UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeAmount && o.LastConsumeTime < targetDate, update: Update
                .Set(o => o.CycleClearCount, 0)
                .Set(o => o.Amount, 0)
                .Set(o => o.ConsumeNum, 0));
            await UpdateManyAsync(o => cycleClearIds.Contains(o.QuestID) && o.QuestClearType == Enum.MemberQuest.MemberQuestClearType.ConsumeNum && o.LastConsumeTime < targetDate, update: Update
                .Set(o => o.CycleClearCount, 0)
                .Set(o => o.Amount, 0)
                .Set(o => o.ConsumeNum, 0));
        }
    }
}
