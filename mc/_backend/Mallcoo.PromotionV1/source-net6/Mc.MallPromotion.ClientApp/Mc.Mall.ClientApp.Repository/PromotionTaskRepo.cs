using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 增加任务
    /// </summary>
    public class PromotionTaskRepo:MallSPBaseRepository_Mongo<PromotionTask, long>
    {
        #region 根据taskNo查询数据
        /// <summary>
        /// 根据taskNo查询数据
        /// </summary>
        /// <param name="taskNo">taskNo</param>
        /// <returns></returns>
        public async Task<PromotionTask> GetPromotionTaskByOrderID(string taskNo)
        {
            var filter = Filter.Eq(nameof(PromotionTask.TaskNo), taskNo);
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 更改任务
        /// <summary>
        /// 更改任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="msg">描述</param>
        /// <returns></returns>
        public async Task<PromotionTask> ModifyStatus(long id,string msg)
        {
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Failure)
                .Set(nameof(PromotionTask.Desc),msg);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion 

        #region 把任务改为完成
        public async Task CompleteTask(long id)
        {
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Success);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 重启任务
        /// <summary>
        /// 重启任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns></returns>
        public async Task ResetTask(long id, string msg)
        {
            var filter = Filter.Eq(nameof(PromotionTask.ID), id);
            var update = Update.Set(nameof(PromotionTask.Status), PromotionTaskStatus.Queue).Set(nameof(PromotionTask.Desc), msg);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

    }
}
