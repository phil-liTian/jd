using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 查询任务数据
    /// </summary>
    public class ActivityBillingTaskRepo: MallSPBaseRepository_Mongo<ActivityBillingTask, long>
    {
        #region 判断是否存在
        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsExists()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status ,  Mall.Enum.PromotionTaskStatus.Queue),
                                Filter.Lt(x => x.ExecuteTime,DateTime.Now)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 查询一条待处理的数据
        /// <summary>
        /// 查询一条待处理的数据
        /// </summary>
        /// <returns></returns>
        public async Task<ActivityBillingTask> GetBillingTask()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue),
                                Filter.Lt(x => x.ExecuteTime, DateTime.Now)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                               .Inc(x => x.TryCount, 1);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改任务状态以及执行时间
        /// <summary>
        /// 修改任务状态以及执行时间
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mess">重启描述</param>
        /// <returns></returns>
        public async Task ResetTask(long id,string mess ="")
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Queue)
                               .Set(x => x.ExecuteTime,DateTime.Now.AddSeconds(30));
            if(!string.IsNullOrEmpty(mess))
            {
                update = update.Set(x => x.Desc,mess);
            }
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 开票失败
        /// <summary>
        /// 开票失败
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="mess">描述</param>
        /// <returns></returns>
        public async Task FailTask(long id,string mess)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Failure)
                               .Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion
        #region 开票成功
        /// <summary>
        /// 开票成功
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="mess">描述</param>
        /// <returns></returns>
        public async Task SuccessfulTask(long id, string mess)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, Mall.Enum.PromotionTaskStatus.Executing)
                );
            var update = Update.Set(x => x.Status, Mall.Enum.PromotionTaskStatus.Success)
                               .Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

    }
}
