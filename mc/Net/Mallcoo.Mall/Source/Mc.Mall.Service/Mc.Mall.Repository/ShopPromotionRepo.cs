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
            var result = await GetListAsync(filter);
            return result;
        }
    }
}
