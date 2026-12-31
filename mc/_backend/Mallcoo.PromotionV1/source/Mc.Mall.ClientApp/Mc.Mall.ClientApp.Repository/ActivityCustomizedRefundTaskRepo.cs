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
    /// 定制退款任务
    /// </summary>
    public class ActivityCustomizedRefundTaskRepo : MallSPBaseRepository_Mongo<ActivityCustomizedRefundTask, long>
    {
        #region 根据taskNo查询数据
        /// <summary>
        /// 根据taskNo查询数据
        /// </summary>
        /// <param name="taskNo">taskNo</param>
        /// <returns></returns>
        public async Task<ActivityCustomizedRefundTask> GetCustomizedRefundTaskByTaskNo(string taskNo)
        {
            var filter = Filter.Eq(x => x.TaskNo, taskNo);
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
        public async Task<ActivityCustomizedRefundTask> ModifyStatus(long id, string msg)
        {
            var filter = Filter.Eq(nameof(ActivityCustomizedRefundTask.ID), id);
            var update = Update.Set(nameof(ActivityCustomizedRefundTask.Status), PromotionTaskStatus.Success)
                .Set(nameof(ActivityCustomizedRefundTask.Desc), msg);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion 
    }
}
