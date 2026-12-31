using Mc.Discount.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.Repository
{
    public class DiscountRuleSettingRepo : DiscountBaseRepository_Mongo<DiscountRuleSetting, string>
    {
        public async Task<DiscountRuleSetting> GetItem(long mallID, int busiType, string busiID)
        {
            var filter = GetFilter(mallID, busiType, busiID);
            var list = await GetAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<DiscountRuleSetting> GetFilter(long mallID, int busiType, string busiID)
        {
            List<FilterDefinition<DiscountRuleSetting>> filterList = new List<FilterDefinition<DiscountRuleSetting>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }
            filterList.Add(Filter.Where(x => x.BusiType == busiType));
            if (!string.IsNullOrWhiteSpace(busiID))
            {
                filterList.Add(Filter.Where(x => x.BusiID == busiID));
            }
           
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
