using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.HF.ContractModels;
using MongoDB.Repository;

namespace Mc.CardVoucher.TS.Service.ChangeCouponSync
{
    /// <summary>
    /// 券变更（核销、口令核销、核销回滚、作废）接口补全任务推送到hangfire service
    /// </summary>
    public class ChangeCouponSyncService
    {
        #region GetInstance
        private static Lazy<ChangeCouponSyncService> _lazy = new Lazy<ChangeCouponSyncService>(() => { return new ChangeCouponSyncService(); });
        public static ChangeCouponSyncService GetInstance => _lazy.Value;
        private ChangeCouponSyncService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券变更接口后续流程补全任务 - 异步仓储
        /// </summary>
        private ChangeCouponFollowUpTaskRepositoryAsync ccfutRepAsync => RepositoryContainer.Resolve<ChangeCouponFollowUpTaskRepositoryAsync>();
        #endregion

        #region 券变更接口后续流程塞入Hangfire的周期性任务
        /// <summary>
        /// 券变更接口后续流程塞入Hangfire的周期性任务 每批次获取的任务数据条数
        /// </summary>
        private const int CHANGE_COUPON_SYNC_HANGFIRE_LIMIT = 500;

        /// <summary>
        /// 券变更接口后续流程塞入Hangfire的周期性任务
        /// 包含：核销/口令核销、核销回滚、作废
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> ChangeCouponSyncHangfire()
        {
            #region 获取一批待执行的任务
            var taskList = await ccfutRepAsync.GetWait(CHANGE_COUPON_SYNC_HANGFIRE_LIMIT);
            if (taskList == null || taskList.Count == 0) { return JobResponse.Ok(null, "暂无待处理任务"); }
            #endregion

            //处理任务
            List<ChangeCouponFollowUpTask> successTaskList = CallHandle(taskList);

            #region 标记已处理的任务数据
            if (successTaskList.Count > 0)
            {
                await ccfutRepAsync.PressIn(successTaskList.Select(x => x.ID));
            }
            #endregion

            return JobResponse.Ok(null, string.Format("任务处理完成，本次共处理{0}条", successTaskList.Count));
        }

        #region 将任务压入hangfire
        /// <summary>
        /// 将任务压入hangfire
        /// </summary>
        /// <param name="taskList">待处理任务集合</param>
        /// <returns></returns>
        private List<ChangeCouponFollowUpTask> CallHandle(List<ChangeCouponFollowUpTask> taskList)
        {
            //推入hangfire成功的任务集合
            List<ChangeCouponFollowUpTask> successTaskList = new List<ChangeCouponFollowUpTask>(taskList.Count);

            #region 将任务推入hangfire
            foreach (var task in taskList)
            {
                bool result = ChangeSyncToHangfireFactory.Get(task.ChangeType).SyncToHangfire(task);
                if (result)
                {
                    successTaskList.Add(task);
                }
            }
            #endregion

            return successTaskList;
        }
        #endregion

        #endregion
    }
}
