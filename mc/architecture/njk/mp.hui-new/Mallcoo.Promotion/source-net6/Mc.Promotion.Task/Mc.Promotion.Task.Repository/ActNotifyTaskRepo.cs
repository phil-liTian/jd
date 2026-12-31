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
    /// 查询支付结果
    /// </summary>
    public class ActNotifyTaskRepo : MallSPBaseRepository_Mongo<ActNotifyTask, long>
    {
        #region 是否存在数据
        /// <summary>
        /// 判断是否存在排队中的数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsExists()
        {
            var filter = Filter.Eq(x => x.ExecuteStatus, 1);
            return await base.ExistsAsync(filter);
        }
        #endregion

        #region 查询多条排队中的数据
        /// <summary>
        /// 查询多条排队中的数据
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<ActNotifyTask>> GetQueueList(int limit = 10)
        {
            var filter = Filter.Eq(x => x.ExecuteStatus, 1);
            return await base.GetListAsync(filter:filter,sort:Sort.Ascending(x => x.ID),limit:limit);
        }
        #endregion

        #region 排队中改为执行中
        /// <summary>
        /// 排队中改为执行中
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActNotifyTask> QueueToExecute(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID,id),
                                Filter.Eq(x => x.ExecuteStatus,1)
                );
            var update = Update.Set(x => x.ExecuteStatus, 2).Inc(x => x.RetryOverCount,-1);
            return await base.FindOneAndUpdateAsync(filter:filter,update:update);
        }
        #endregion

        #region 执行中改为排队中
        /// <summary>
        /// 执行中改为排队中
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActNotifyTask> ExecuteToQueue(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.ExecuteStatus, 2)
                );
            var update = Update.Set(x => x.ExecuteStatus, 1);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 执行完成Or失败则删除当前任务表数据 把数据写入记录数据
        /// <summary>
        /// 清理数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActNotifyTask> QueueClear(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.ExecuteStatus, 2)
                );
           return await base.FindOneAndDeleteAsync(filter);
        }
        #endregion

    }
}
