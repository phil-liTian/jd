using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ChangShaIFS;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.CSIFS
{
    public class IFSUserGiveBonusRecordRepository : CustomBaseRepository_Mongo<IFSUserGiveBonusRecord, long>
    {
        public async Task<Tuple<List<IFSUserGiveBonusRecord>, long>> GetGiveBonusRecords(long mallID, string userID, string cardNo, string shopName, string ruleTitle, DateTime? StartTime, DateTime? EndTime, string GiveBonus, bool? Result)
        {
            var filter = GetFilter(mallID, userID, cardNo, shopName, ruleTitle, StartTime, EndTime, GiveBonus, Result);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
            long count = await CountAsync(filter);
            return new Tuple<List<IFSUserGiveBonusRecord>, long>(list, count);
        }

        public async Task<Tuple<List<IFSUserGiveBonusRecord>, long>> GetGiveBonusRecords(long mallID, string userID, string cardNo, string shopName, string ruleTitle, DateTime? StartTime, DateTime? EndTime, string GiveBonus, bool? Result, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, userID, cardNo, shopName, ruleTitle, StartTime, EndTime, GiveBonus, Result);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<IFSUserGiveBonusRecord>, long>(list, count);
        }

        private FilterDefinition<IFSUserGiveBonusRecord> GetFilter(long mallID, string userID, string cardNo, string shopName, string ruleTitle, DateTime? StartTime, DateTime? EndTime, string GiveBonus, bool? Result)
        {
            List<FilterDefinition<IFSUserGiveBonusRecord>> filterList = new List<FilterDefinition<IFSUserGiveBonusRecord>>
            {
                Filter.Where(x => x.MallID == mallID&&!x.IsDel)
            };
            if (!string.IsNullOrWhiteSpace(ruleTitle))
            {
                filterList.Add(Filter.Where(x => x.RuleTitle.Contains(ruleTitle)));
            }
            if (!string.IsNullOrWhiteSpace(userID))
            {
                filterList.Add(Filter.Where(x => x.UserID.ToString() == userID));
            }
            if (!string.IsNullOrWhiteSpace(cardNo))
            {
                filterList.Add(Filter.Where(x => x.CardNo == cardNo));
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                filterList.Add(Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            if (StartTime.HasValue && EndTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= StartTime.Value && x.CreateTime <= EndTime.Value));
            }
            if (!string.IsNullOrWhiteSpace(GiveBonus))
            {
                filterList.Add(Filter.Where(x => x.GiveBonus.ToString() == GiveBonus));
            }
            if (!string.IsNullOrWhiteSpace(cardNo))
            {
                filterList.Add(Filter.Where(x => x.CardNo == cardNo));
            }
            if (Result.HasValue)
            {
                filterList.Add(Filter.Where(x => x.Result == Result.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
