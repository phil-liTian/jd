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
    public class ShopReductionBudgetRepo : ParkBaseRepository_Mongo<ShopReductionBudgetData, string>
    {
        public async Task<ShopReductionBudgetData> GetModel(long MallID, long ShopID)
        {
            var filter = GetFilter(MallID, ShopID);
            var list = await GetAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<ShopReductionBudgetData> GetFilter(long MallID, long ShopID)
        {
            List<FilterDefinition<ShopReductionBudgetData>> filterList = new List<FilterDefinition<ShopReductionBudgetData>>();

            filterList.Add(Filter.Where(x => x.MallID == MallID && x.ShopID == ShopID));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
