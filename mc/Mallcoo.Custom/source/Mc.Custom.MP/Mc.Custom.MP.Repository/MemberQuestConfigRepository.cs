using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MemberQuest;
using Mc.Custom.Enum.MemberQuest;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class MemberQuestConfigRepository : CustomBaseRepository_Mongo<MemberQuestConfig, long>
    {
        public async Task<Tuple<List<MemberQuestConfig>, long>> GetList(long mallID, int pageSize, int pageIndex, string questName = "", Status? status = null, MemberQuestType? questType = null, SortDefinition<MemberQuestConfig> sort = null)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.Status == status.Value));
            }
            //else
            //{
            //    filter = Filter.And(filter, Filter.Where(o => o.Status != Status.Deleted));
            //}
            if (questType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.QuestType == questType.Value));
            }
            if (!string.IsNullOrEmpty(questName))
            {
                filter = Filter.And(filter, Filter.Regex(o => o.QuestName, questName));
            }
            var count = await base.CountAsync(filter);
            if (sort == null)
            {
                sort = Sort.Descending(x => x.Rank).Descending(x => x.ID);
            }
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<MemberQuestConfig>, long>(list, count);
        }

        public async Task UpdateOne(long mallID, MemberQuestConfig model)
        {
            var filter = Filter.Where(x => x.ID == model.ID && x.MallID == mallID);
            //var update = Builders<MemberQuestConfig>.Update.Set(x => x.QuestName, model.QuestName)
            //    .Set(x => x.QuestPrize, model.QuestPrize).Set(x => x.QuestType, model.QuestType)
            //    .Set(x => x.Desc, model.Desc).Set(x => x.ClearUrl, model.ClearUrl)
            //    .Set(x => x.ClearCount, model.ClearCount).Set(x => x.IsRepeatClear, model.IsRepeatClear)
            //    .Set(x => x.CycleType, model.CycleType).Set(x => x.CycleClearCount, model.CycleClearCount)
            //    .Set(x => x.StartTime, model.StartTime).Set(x => x.EndTime, model.EndTime)
            //    .Set(x => x.RuleID, model.RuleID).Set(x => x.Rank, model.Rank)
            //    .Set(x => x.UpdatorID, model.UpdatorID).Set(x => x.UpdateTime, model.UpdateTime);
            //await base.UpdateOneAsync(filter, update);
            await base.UpdateOneAsync(filter, model);
        }

        public async Task<bool> ChangeStatus(long mallID, long id, Status? status, bool? isShow, string updator, long updatorID)
        {
            var updater = Builders<MemberQuestConfig>.Update.Set(o => o.UpdateTime, DateTime.Now).Set(o => o.Updator, updator).Set(o => o.UpdatorID, updatorID);

            if (status.HasValue)
            {
                updater = updater.Set(o => o.Status, status);
            }
            if (isShow.HasValue)
            {
                updater = updater.Set(o => o.IsShow, isShow);
            }

            var result = await base.UpdateOneAsync(Filter.Where(o => o.ID == id && o.MallID == mallID), updater);

            return true;
            //return false;
        }

        public async Task<MemberQuestConfig> GetAsync(long mallID, long id)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.ID == id);
            return await base.GetAsync(filter);
        }

        public async Task<bool> CheckRuleID(long mallID, long id)
        {
            var activity = await GetAsync(mallID, id);
            if (await base.ExistsAsync(Filter.Where(o => o.MallID == mallID && o.RuleID == activity.RuleID && o.ID != id && o.Status == Status.Normal)))
            {
                return false;
            }
            return true;
        }
    }
}
