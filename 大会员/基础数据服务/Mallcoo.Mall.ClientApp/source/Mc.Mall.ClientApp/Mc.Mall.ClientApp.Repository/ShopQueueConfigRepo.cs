using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    //餐饮排号
    public class ShopQueueConfigRepo : MallSPBaseRepository_Mongo<ShopQueueConfig, long>
    {
        public async Task<ShopQueueConfig> GetByMallIDAndShopID(long mallID, long shopID)
        {
            List<FilterDefinition<ShopQueueConfig>> filterList = new List<FilterDefinition<ShopQueueConfig>>();
            filterList.Add(Filter.Eq(nameof(ShopQueueConfig.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(ShopQueueConfig.ShopID), shopID));
            filterList.Add(Filter.Eq(nameof(ShopQueueConfig.Status), Status.Normal));

            return await base.GetAsync(Filter.And(filterList));
        }
    }
}
