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
    public class MemberQuestConfigRepo : CustomBaseRepository_Mongo<MemberQuestConfig, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="questName"></param>
        /// <param name="questType"></param>
        /// <param name="mallcardTypeId"></param>
        /// <param name="orIds">或者ID在此集合(忽略questName、questType、mallcardTypeId条件)</param>
        /// <returns></returns>
        public async Task<List<MemberQuestConfig>> GetList(long mallID, string questName = "", MemberQuestType? questType = null, long mallcardTypeId = 0, IEnumerable<long> orIds = null, bool? isShow = null)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.Status == Status.Normal);
            var filter2 = Filter.Empty;
            if (questType.HasValue)
            {
                filter2 = Filter.And(filter2, Filter.Where(o => o.QuestType == questType.Value));
            }
            if (!string.IsNullOrEmpty(questName))
            {
                filter2 = Filter.And(filter2, Filter.Regex(o => o.QuestName, questName));
            }
            if (isShow.HasValue)
            {
                filter2 = Filter.And(filter2, Filter.Eq(o => o.IsShow, isShow.Value));
            }
            if (orIds != null && orIds.Count() > 0)
            {
                filter2 = Filter.Or(filter2, Filter.Where(o => orIds.Contains(o.ID)));
            }
            filter = Filter.And(filter, filter2);
            //var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.Rank).Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort);
            var now = DateTime.Now;
            list = list.Where(o => o.QuestType != MemberQuestType.Period || (o.QuestType == MemberQuestType.Period && o.StartTime <= now && o.EndTime >= now)).ToList();
            if (mallcardTypeId != 0)
            {
                if (orIds != null && orIds.Count() > 0)
                {
                    list = list.Where(o => o.IsRestrictMallCardTypeID == false || o.MallCardTypeIDs.Contains(mallcardTypeId) || orIds.Contains(o.ID)).ToList();
                }
                else
                {
                    list = list.Where(o => o.IsRestrictMallCardTypeID == false || o.MallCardTypeIDs.Contains(mallcardTypeId)).ToList();
                }
            }
            return list;
            //return new Tuple<List<MemberQuestConfig>, long>(list, count);
        }

    }
}
