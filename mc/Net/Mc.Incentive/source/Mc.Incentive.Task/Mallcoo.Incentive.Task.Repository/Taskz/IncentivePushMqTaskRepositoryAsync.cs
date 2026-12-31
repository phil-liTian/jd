using Mc.Incentive.Entity.Taskz;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Repository.Taskz
{
    /// <summary>
    /// 满赠推送队列任务仓储
    /// </summary>
    public class IncentivePushMqTaskRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentivePushMqTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(IncentivePushMqTask entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">每批最大条数</param>
        /// <param name="maxCount">任务最大执行次数</param>
        /// <returns></returns>
        public async Task<List<IncentivePushMqTask>> GetWaitList(int limit, int maxCount)
        {
            //只获取最近20秒未执行过、且未到最大重试次数的任务
            var filter = Filter.Where(x => x.UpdateTime < DateTime.Now.AddSeconds(-20) && x.Count < maxCount);

            return await GetListAsync(filter: filter, limit: limit);
        }

        /// <summary>
        /// 任务执行失败
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="desc">描述</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Fail(string id, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.Count, 1).Inc(x => x.Desc, desc).Inc(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 任务执行成功
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Success(string id)
        {
            var filter = Filter.Where(x => x.ID == id);

            await DeleteOneAsync(filter);
        }
    }
}
