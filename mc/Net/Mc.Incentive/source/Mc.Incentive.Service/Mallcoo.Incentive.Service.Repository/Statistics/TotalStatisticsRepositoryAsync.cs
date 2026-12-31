using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using MongoDB.Driver;

namespace Mc.Incentive.Service.Repository.Statistics
{
    /// <summary>
    /// 满赠参与总统计-异步仓储
    /// </summary>
    public class TotalStatisticsRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<TotalStatisice, string>
    {
        /// <summary>
        /// 修改总统计数量（没有则新增）
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOrInsert(TotalStatisice entity)
        {
            var filter = Filter.Where(x => x.MallID == entity.MallID && x.CreateDay == entity.CreateDay);
            var update = Update.Inc(x => x.JoinCount, entity.JoinCount).Set(x => x.CreateTime, entity.CreateTime);
            var result = await FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
            return result != null ? true : false;
        }
    }
}