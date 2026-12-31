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
    /// 商户与活动的对应关系
    /// </summary>
    public class ShopActivityRepo : MallSPBaseRepository_Mongo<ShopActivity, string>
    {
        /// <summary>
        /// 获取所有可用的活动与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopActivity>> GetSAList()
        {
            var filter = Filter.Empty;
            var projection = Projection.Include(x => x.MallID).Include(x => x.ActivityID).Include(x => x.ShopID);

            var result = await GetListAsync(filter, projection);
            return result;
        }

        /// <summary>
        /// 获取所有可用的优惠与商户对应关系
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopActivity>> GetSAListByMallIdList(List<long> mallIdList)
        {
            var filter = Filter.In(x => x.MallID, mallIdList);
            var projection = Projection.Include(x => x.MallID).Include(x => x.ActivityID).Include(x => x.ShopID);
            var result = await GetListAsync(filter, projection);
            return result;
        }
    }
}
