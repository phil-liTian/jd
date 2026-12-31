using Mc.Coupon.Weixin.Entity.Taskz;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Repository
{
    /// <summary>
    /// 商场券模板更新任务 异步仓储
    /// </summary>
    public class MallRuleAsyncTaskRepoAsync : WxCouponBaseRepository_MongoAsync<MallRuleAsyncTask, string>
    {
        /// <summary>
        /// 获取一条待处理的任务
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<MallRuleAsyncTask> GetWait(int count)
        {
            return await GetAsync(x => x.Count < count);
        }

        /// <summary>
        /// 完成一条指定的任务
        /// </summary>
        /// <param name="taskID">任务ID</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Finish(string taskID)
        {
            await DeleteOneAsync(x => x.ID == taskID);
        }
    }
}
