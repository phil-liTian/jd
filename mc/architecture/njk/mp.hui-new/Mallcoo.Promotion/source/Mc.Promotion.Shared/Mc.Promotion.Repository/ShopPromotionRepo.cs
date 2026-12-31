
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
    /// 商户与优惠对应关系
    /// </summary>
    public class ShopPromotionRepo : MallSPBaseRepository_Mongo<ShopPromotion, string>
    {

        /// <summary>
        /// 获取所有可用的优惠与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopPromotion>> GetSPList()
        {
            List<FilterDefinition<ShopPromotion>> filterList = new List<FilterDefinition<ShopPromotion>>();
            var filter = Filter.And(filterList);

            var projection = Projection.Include(x => x.MallID).Include(x => x.PromotionID).Include(x => x.ShopID);

            var result = await GetListAsync(filter,projection);
            return result;
        }

        /// <summary>
        /// 获取当前商户对应的所有优惠关系（已去重）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<HashSet<long>> GetShopPIDList(long mallID, long shopID)
        {
            HashSet<long> PromotionIDList = new HashSet<long>();
            List<FilterDefinition<ShopPromotion>> filterList = new List<FilterDefinition<ShopPromotion>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ShopID, shopID));
            var filter = Filter.And(filterList);
            var result = await GetListAsync(filter);
            foreach (var r in result)
            {
                PromotionIDList.Add(r.PromotionID);
            }
            return PromotionIDList;
        }
    }
}
