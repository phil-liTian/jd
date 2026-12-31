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
    /// 商户与活动的对应关系
    /// </summary>
    public class ShopActivityRepo : MallSPBaseRepository_Mongo<ShopActivity, string>
    {

        /// <summary>
        /// 商户与活动的对应关系（已去重）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<HashSet<long>> GetActivityIDList(long mallID, long shopID)
        {
            HashSet<long> activityIDList = new HashSet<long>();
            /* List<FilterDefinition<ShopActivity>> filterList = new List<FilterDefinition<ShopActivity>>();
             filterList.Add(Filter.Eq(x => x.MallID, mallID));
             filterList.Add(Filter.Eq(x => x.ShopID, shopID));
             var filter = Filter.And(filterList);*/
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.ShopID,shopID)
                );
            var list = await base.GetListAsync(filter);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    activityIDList.Add(item.ActivityID);
                }
            }
            return activityIDList;
        }
    }
}
