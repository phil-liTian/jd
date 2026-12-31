using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.MP.Repository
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

        /// <summary>
        /// 新增一条配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task Add(IncentiveConfig config)
        {
            await InsertAsync(config);
        }

        /// <summary>
        /// 修改一条指定配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task Modify(IncentiveConfig config)
        {
            var filter = Filter.Where(x => x.ID == config.ID);
            var update = Update.Set(x => x.CantStackConsume, config.CantStackConsume).Set(x => x.UpdateID, config.UpdateID)
                .Set(x => x.UpdateName, config.UpdateName).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
    }
}
