using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    public class ShopConfigRepo : MallSPBaseRepository_Mongo<ShopConfig, long>
    {
        public async Task<ShopConfig> GetByMallIDAndShopID(long mallID, long shopID)
        {
            List<FilterDefinition<ShopConfig>> filterList = new List<FilterDefinition<ShopConfig>>();
            filterList.Add(Filter.Eq(nameof(ShopConfig.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(ShopConfig.ShopID), shopID));

            return await base.GetAsync(Filter.And(filterList));
        }
    }
}
