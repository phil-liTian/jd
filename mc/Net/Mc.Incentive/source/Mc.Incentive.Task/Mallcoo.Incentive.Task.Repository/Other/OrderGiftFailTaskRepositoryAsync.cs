using Mc.Incentive.Entity.Other;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Repository.Other
{
    /// <summary>
    /// 赠品发放错误的订单处理任务实体-异步仓储
    /// </summary>
    [Obsolete]
    public class OrderGiftFailTaskRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<OrderGiftFailTask, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(OrderGiftFailTask entity)
        {
            if (entity == null)
            {
                return;
            }
            await InsertAsync(entity);
        }

        /// <summary>
        /// 获取指定条数的需要处理的任务集合
        /// </summary>
        /// <param name="executeCount">最多执行次数</param>
        /// <param name="minutes">间隔时间（单位分钟）</param>
        /// <param name="limit">获取条数</param>
        /// <returns></returns>
        public async Task<List<OrderGiftFailTask>> GetListByWait(int executeCount, int minutes,int limit)
        {
            if (executeCount < 1 || minutes < 1)
            {
                return null;
            }
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.ExecuteCount < executeCount
            && x.CreateTime < nowTime.AddMinutes(-minutes));

            return await GetListAsync(filter: filter,limit:limit);
        }

        /// <summary>
        /// 将指定的一条任务变更为已处理
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateProcess(OrderGiftFailTask entity)
        {
            if (entity == null)
            {
                return;
            }
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.ID == entity.ID);
            var update = Update.Set(x => x.State, entity.State)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Desc, entity.Desc)
                .Inc(x => x.ExecuteCount, 1);
            await UpdateOneAsync(filter: filter, update: update);
        }
    }
}
