using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class DiscountRuleSettingRepo : DiscountBaseRepository_Mongo<DiscountRuleSetting, string>
    {
        public async Task<DiscountRuleSetting> GetModel(long mallID, int busiType, string busiID)
        {
            var filter = GetFilterSort(mallID, busiType, busiID);
            var list = await GetAsync(filter: filter, sort: Sort.Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<DiscountRuleSetting> GetFilterSort(long mallID, int busiType, string busiID)
        {
            List<FilterDefinition<DiscountRuleSetting>> filterList = new List<FilterDefinition<DiscountRuleSetting>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.BusiType == busiType));

            if (!string.IsNullOrWhiteSpace(busiID))
            {
                filterList.Add(Filter.Where(x => x.BusiID == busiID));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
