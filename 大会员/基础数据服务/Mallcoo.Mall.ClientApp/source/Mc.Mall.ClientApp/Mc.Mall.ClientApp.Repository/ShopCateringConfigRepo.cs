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
    //餐饮配置
    public class ShopCateringConfigRepo : MallSPBaseRepository_Mongo<ShopCateringConfig, long>
    {
        public async Task<ShopCateringConfig> GetByMallIDAndShopID(long mallID, long shopID)
        {
            List<FilterDefinition<ShopCateringConfig>> filterList = new List<FilterDefinition<ShopCateringConfig>>();
            filterList.Add(Filter.Eq(nameof(ShopCateringConfig.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(ShopCateringConfig.ShopID), shopID));
            filterList.Add(Filter.Eq(nameof(ShopCateringConfig.Status), Status.Normal));
            return await base.GetAsync(Filter.And(filterList));
        }
    }
}
