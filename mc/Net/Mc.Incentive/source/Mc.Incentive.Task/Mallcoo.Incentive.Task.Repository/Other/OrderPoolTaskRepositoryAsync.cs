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
    public class OrderPoolTaskRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<OrderPoolTask, string>
    {
        /// <summary>
        /// 新增一条待处理的订单任务数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Insert(OrderPoolTask entity)
        {
            entity.ID = string.Format("{0}_{1}", entity.PoolTaskType.ToString(), entity.OrderID);
            await InsertAsync(entity);
        }

        /// <summary>
        /// 获取一条待处理的订单任务并锁定该条数据
        /// </summary>
        /// <param name="type">任务类别</param>
        /// <param name="executeCount">最多执行次数</param>
        /// <param name="intervalSeconds">每次任务之间的执行间隔（单位：秒）</param>
        /// <returns></returns>
        public async Task<OrderPoolTask> GetByLock(PoolTaskType type, int executeCount, int intervalSeconds)
        {
            if (executeCount < 1 || intervalSeconds <= 0)
            {
                return null;
            }
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.PoolTaskType == type && x.ExecuteCount < executeCount
            && (!x.IsLock || x.LockTime <= nowTime.AddSeconds(-intervalSeconds)));
            var update = Update.Set(x => x.IsLock, true).Set(x => x.LockTime, nowTime).Inc(x => x.ExecuteCount, 1);

            return await FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 锁定一批准备处理的任务
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SetManyLock(IEnumerable<string> ids)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && ids.Contains(x.ID));
            var update = Update.Set(x => x.IsLock, true).Set(x => x.LockTime, nowTime).Inc(x => x.ExecuteCount, 1).Set(x => x.UpdateTime, nowTime);

            await UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 获取待处理的订单任务的集合
        /// </summary>
        /// <param name="type">任务类别</param>
        /// <param name="executeCount">最多执行次数</param>
        /// <param name="intervalSeconds">每次任务之间的执行间隔（单位：秒）</param>
        /// <param name="takeCount">获取的条数</param>
        /// <returns></returns>
        public async Task<List<OrderPoolTask>> GetList(PoolTaskType type, int executeCount, int intervalSeconds, int takeCount)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.PoolTaskType == type && x.ExecuteCount < executeCount
            && x.LockTime <= nowTime.AddSeconds(-intervalSeconds));

            return await GetListAsync(filter: filter, limit: takeCount);
        }

        /// <summary>
        /// 更新订单池任务状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateTask(OrderPoolTask entity)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.ID == entity.ID);
            var update = Update.Set(x => x.IsLock, entity.IsLock).Set(x => x.LockTime, nowTime).Set(x => x.Request, entity.Request).Set(x => x.Response, entity.Response)
                .Set(x => x.UpdateTime, nowTime).Set(x => x.State, entity.State);

            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 批量更新订单池任务
        /// </summary>
        /// <param name="ids">订单池任务主键集合</param>
        /// <param name="request">请求参数</param>
        /// <param name="response">返回参数</param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateTaskBranch(IEnumerable<string> ids, string request, string response, Enum.StateType state)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.IsLock, false).Set(x => x.LockTime, nowTime).Set(x => x.Request, request).Set(x => x.Response, response)
                .Set(x => x.UpdateTime, nowTime).Set(x => x.State, state).Inc(x => x.ExecuteCount, 1);

            await UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 变更一条已处理的订单发送状态变更任务为待处理
        /// 注：如果没有，则新增一条待处理的订单任务
        /// </summary>
        /// <param name="id">订单任务实体主键ID</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AddSendState(string id, long orderID, long mid)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.SetOnInsert(x => x.ID, id).SetOnInsert(x => x.OrderID, orderID).SetOnInsert(x => x.MallID, mid)
                .SetOnInsert(x => x.PoolTaskType, PoolTaskType.OrderSendState).SetOnInsert(x => x.CreateTime, nowTime)
                .Set(x => x.IsLock, false).Set(x => x.UpdateTime, nowTime).Set(x => x.State, Enum.StateType.Normal)
                .Set(x => x.ExecuteCount, 0).Set(x => x.Request, "").Set(x => x.Response, "");
            await UpdateOneAsync(filter: filter, update: update, isUpsert: true);
        }
    }
}
