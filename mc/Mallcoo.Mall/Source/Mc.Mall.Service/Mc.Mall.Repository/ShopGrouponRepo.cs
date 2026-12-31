using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 商户与团购对应关系
    /// </summary>
    public class ShopGrouponRepo : MallSPBaseRepository_Mongo<ShopGroupon, string>
    {
        /// <summary>
        /// 获取所有可用的团购与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopGroupon>> GetSGList()
        {
            List<FilterDefinition<ShopGroupon>> filterList = new List<FilterDefinition<ShopGroupon>>();
            var filter = Filter.And(filterList);
            var result = await GetListAsync(filter);
            return result;
        }

        /// <summary>
        /// 获取商户中包含哪些团购信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<List<long>> GetShopGrouponIDList(long mallId, long shopId)
        {
            var filter = Filter.Eq(nameof(ShopGroupon.MallID), mallId)
                            & Filter.Eq(nameof(ShopGroupon.ShopID), shopId);
            var list = await this.GetListAsync(filter);

            return list.Select(l => l.GrouponID).ToList();
        }

    }
}
