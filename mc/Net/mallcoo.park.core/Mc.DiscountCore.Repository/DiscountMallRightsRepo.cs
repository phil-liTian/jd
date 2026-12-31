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
    public class DiscountMallRightsRepo : DiscountBaseRepository_Mongo<DiscountMallRights, long>
    {
        public async Task<DiscountMallRights> GetItem(long mallID, int busiType)
        {
            var filter = GetFilter(mallID, busiType);
            var list = await GetAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<DiscountMallRights> GetFilter(long mallID, int busiType)
        {
            List<FilterDefinition<DiscountMallRights>> filterList = new List<FilterDefinition<DiscountMallRights>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }
            filterList.Add(Filter.Where(x => x.BusiType == busiType));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
