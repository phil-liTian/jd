using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Repository.Statistics
{
    /// <summary>
    /// 满赠参与总统计-异步仓储
    /// </summary>
    public class TotalStatisiceRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<TotalStatisice, string>
    {
        /// <summary>
        /// 修改总统计数量（没有则新增）
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOrInsert(TotalStatisice entity)
        {
            var filter = Filter.Where(x => x.CreateDay == entity.CreateDay && x.MallID == entity.MallID);
            var update = Update.Inc(x => x.JoinCount, entity.JoinCount).Set(x => x.CreateTime, entity.CreateTime);
            var result = await FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
            return result != null ? true : false;
        }
    }
}
