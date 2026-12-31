using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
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
        /// 获取当前商户对应的所有优惠关系（已去重）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<HashSet<long>> GetShopPIDList(long mallID, long shopID)
        {
            HashSet<long> PromotionIDList = new HashSet<long>();
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.ShopID,shopID)
                );
          /*  filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ShopID, shopID));
            var filter = Filter.And(filterList);*/
            var result = await base.GetListAsync(filter);
            foreach (var r in result)
            {
                PromotionIDList.Add(r.PromotionID);
            }
            return PromotionIDList;
        }
    }
}
