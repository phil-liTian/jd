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
    /// 每日满赠参与统计-异步仓储
    /// </summary>
    public class DailyStatisiceRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<DailyStatisice, string>
    {
        /// <summary>
        /// 满赠参加数量的每日统计更新（如果没有则新增）
        /// </summary>
        /// <param name="entity">每日统计实体</param>
        /// <returns></returns>
        public async Task<bool> UpdateOrInsert(DailyStatisice entity)
        {
            var filter = Filter.Where(x => x.MallID == entity.MallID && x.IBRID == entity.IBRID && x.IARID == entity.IARID
            && x.CreateDay == entity.CreateDay);
            var update = Update.Inc(x => x.JoinCount, entity.JoinCount).Set(x => x.CreateTime, entity.CreateTime);

            var result = await FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true);
            return result != null ? true : false;
        }
    }
}
