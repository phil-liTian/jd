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
    /// <summary>
    /// 商户与活动的对应关系
    /// </summary>
    public class ShopActivityRepo: MallSPBaseRepository_Mongo<ShopActivity,string>
    {
        /// <summary>
        /// 商户与活动的对应关系（已去重）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<HashSet<long>> GetActivityIDList(long mallID,long shopID)
        {
            HashSet<long> activityIDList = new HashSet<long>();
            List<FilterDefinition<ShopActivity>> filterList = new List<FilterDefinition<ShopActivity>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ShopID, shopID));
            var filter = Filter.And(filterList);
            var result = await GetListAsync(filter);
            foreach(var item in result)
            {
                activityIDList.Add(item.ActivityID);
            }
            return activityIDList;
        }
    }
}
