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

namespace Mc.Custom.MP.Repository
{
    public class MemberQuestHistoryRepository : CustomBaseRepository_Mongo<MemberQuestHistory, long>
    {

        public async Task<Tuple<List<MemberQuestHistory>, long>> GetList(long mallID, long?
            questID = null, string keyWord = null, MemberQuestType? type = null, int pageSize = 10, int pageIndex = 1)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (questID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.QuestID == questID.Value));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                long _temp = 0;
                if (long.TryParse(keyWord, out _temp))
                {
                    filter = Filter.And(filter, Filter.Where(o => o.Mobile == keyWord || o.UID == _temp));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(o => o.Mobile == keyWord));
                }
            }
            //if (!string.IsNullOrEmpty(keyWord))
            //{
            //    filter = Filter.And(filter, Filter.Regex(o => o.QuestName, questName));
            //}
            //if (uid.HasValue)
            //{
            //    filter = Filter.And(filter, Filter.Where(o => o.UID == uid.Value));
            //}
            if (type.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.QuestType == type.Value));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.LastClearTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<MemberQuestHistory>, long>(list, count);
        }

    }
}
