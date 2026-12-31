
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 商户与团购对应关系
    /// </summary>
    public class ShopGrouponRepo : MallSPBaseRepository_Mongo<ShopGroupon, string>
    {
        /// <summary>
        /// 获取当前商户对应的所有团购关系（已去重）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<HashSet<long>> GetShopGIDList(long mallID, long shopID)
        {
            var nowTime = DateTime.Now;
            HashSet<long> PromotionIDList = new HashSet<long>();
            List<FilterDefinition<ShopGroupon>> filterList = new List<FilterDefinition<ShopGroupon>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ShopID, shopID));
            var filter = Filter.And(filterList);
            var result = await GetListAsync(filter);
            foreach (var r in result)
            {
                PromotionIDList.Add(r.GrouponID);
            }
            return PromotionIDList;
        }

        /// <summary>
        /// 获取所有可用的团购与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopGroupon>> GetSGList()
        {
            List<FilterDefinition<ShopGroupon>> filterList = new List<FilterDefinition<ShopGroupon>>();
            var filter = Filter.And(filterList);
            var projection = Projection.Include(x => x.MallID).Include(x => x.GrouponID).Include(x => x.ShopID);
            var result = await GetListAsync(filter,projection);
            return result;
        }
    }
}
