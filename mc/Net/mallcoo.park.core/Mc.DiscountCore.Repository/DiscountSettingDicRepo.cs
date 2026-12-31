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
    public class DiscountSettingDicRepo : DiscountBaseRepository_Mongo<DiscountSettingDic, long>
    {
        public async Task<List<DiscountSettingDic>> GetList(int busiType)
        {
            var filter = GetFilter(busiType);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.SortWeight).Ascending(x => x.ID));
            return list;
        }

        public FilterDefinition<DiscountSettingDic> GetFilter(int busiType)
        {
            List<FilterDefinition<DiscountSettingDic>> filterList = new List<FilterDefinition<DiscountSettingDic>>();

            filterList.Add(Filter.Where(x => x.BusiType == busiType));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
