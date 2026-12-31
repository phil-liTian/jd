using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 商户优惠
    /// </summary>
    public class ShopPromotionRepo : MallSPBaseRepository_Mongo<ShopPromotion, string>
    {
        /// <summary>
        /// 获取所有可用的优惠与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopPromotion>> GetSPList()
        {
            var filter = Filter.Empty;
            var projection = Projection.Include(x => x.MallID).Include(x => x.PromotionID).Include(x => x.ShopID);
            var result = await GetListAsync(filter, projection);
            return result;
        }
        /// <summary>
        /// 获取所有可用的优惠与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopPromotion>> GetSPListByMallIdList(List<long> mallIdList)
        {
            var filter = Filter.In(x => x.MallID, mallIdList);
            var projection = Projection.Include(x => x.MallID).Include(x => x.PromotionID).Include(x => x.ShopID);
            var result = await GetListAsync(filter, projection);
            return result;
        }
    }
}
