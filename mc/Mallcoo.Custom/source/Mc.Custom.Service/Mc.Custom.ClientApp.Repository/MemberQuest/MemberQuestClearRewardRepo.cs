using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MemberQuest;
using Mc.Custom.Enum.MemberQuest;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.MemberQuest
{
    public class MemberQuestClearRewardRepo : CustomBaseRepository_Mongo<MemberQuestClearReward, long>
    {
        public async Task<List<MemberQuestClearReward>> GetList(long mallID, long uid, long questId)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == uid && o.QuestID == questId);
            var list = await base.GetListAsync(filter);
            return list;
        }

        public async Task<Dictionary<long, List<MemberQuestClearReward>>> GetList(long mallID, long uid, IEnumerable<long> questIds)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == uid && questIds.Contains(o.QuestID));
            var list = await base.GetListAsync(filter);
            Dictionary<long, List<MemberQuestClearReward>> result = new Dictionary<long, List<MemberQuestClearReward>>();
            foreach (var item in list)
            {
                if (result.ContainsKey(item.QuestID))
                {
                    result[item.QuestID].Add(item);
                }
                else
                {
                    result.Add(item.QuestID, new List<MemberQuestClearReward>() { item });
                }
            }
            return result;
        }

    }
}
