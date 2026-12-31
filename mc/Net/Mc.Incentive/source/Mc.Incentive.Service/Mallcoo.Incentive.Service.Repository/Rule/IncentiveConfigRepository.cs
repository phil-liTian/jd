using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Repository
{
    /// <summary>
    /// 满赠配置 异步仓储
    /// </summary>
    public class IncentiveConfigRepositoryAsync : IncentiveBaseRepositoryAsync_Mongo<IncentiveConfig, long>
    {
        /// <summary>
        /// 获取商场对应的配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IncentiveConfig> GetByMall(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            return await GetAsync(filter);
        }
    }
}
