using Mc.Coupon.Weixin.Entity.Taskz;
using Mc.Coupon.Weixin.WebApi.Repository.Taskz;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Service.V1
{
    /// <summary>
    /// 商场券模板同步任务service
    /// </summary>
    public class MallRuleAsyncTaskService
    {
        #region GetInstance
        private static Lazy<MallRuleAsyncTaskService> _lazy = new Lazy<MallRuleAsyncTaskService>(() => { return new MallRuleAsyncTaskService(); });
        public static MallRuleAsyncTaskService GetInstance => _lazy.Value;
        private MallRuleAsyncTaskService() { }
        #endregion

        /// <summary>
        /// 商场券模板更新任务 异步仓储实例
        /// </summary>
        private MallRuleAsyncTaskRepoAsync mallRuleAsyncTaskRepAsync = RepositoryContainer.Resolve<MallRuleAsyncTaskRepoAsync>();

        /// <summary>
        /// 新增任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task AddTask(long mallID)
        {
            bool isExists = await mallRuleAsyncTaskRepAsync.ExistsByMall(mallID);
            if (isExists)
            {
                return;
            }

            MallRuleAsyncTask entity = new MallRuleAsyncTask()
            {
                MallID = mallID,
                CreateTime = DateTime.Now
            };
            await mallRuleAsyncTaskRepAsync.Add(entity);
        }
    }
}
