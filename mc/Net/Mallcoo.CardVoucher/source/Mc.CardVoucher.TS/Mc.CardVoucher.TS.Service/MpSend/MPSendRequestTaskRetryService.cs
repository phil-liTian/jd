using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.MpSend
{
    /// <summary>
    /// 后台发券 - 推送到hangfire中去的失败任务重试
    /// </summary>
    public class MPSendRequestTaskRetryService
    {
        #region GetInstance
        private static Lazy<MPSendRequestTaskRetryService> _lazy => new Lazy<MPSendRequestTaskRetryService>(() => new MPSendRequestTaskRetryService());
        public static MPSendRequestTaskRetryService GetInstance => _lazy.Value;
        private MPSendRequestTaskRetryService() { }
        #endregion

        #region Init
        /// <summary>
        /// 后台发券调用发券接口请求任务表 - 异步仓储
        /// </summary>
        private MPSendRequestTaskRepositoryAsync mpsrTaskRepAsync => RepositoryContainer.Resolve<MPSendRequestTaskRepositoryAsync>();

        /// <summary>
        /// 后台发券通用方法类
        /// </summary>
        private MpSendCommon mpsendCommon => new MpSendCommon();
        #endregion

        /// <summary>
        /// 推送到hangfire中失败的任务重试
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Retry()
        {
            #region 获取待处理任务
            var taskList = await mpsrTaskRepAsync.GetListByHFError();
            if (taskList == null || taskList.Count == 0)
            {
                return JobResponse.Ok(null, "暂无待处理任务");
            }
            #endregion

            //将调用发券接口任务写入hangfire中
            await mpsendCommon.AddToHangfire(taskList);

            return JobResponse.Ok(null, $"本次共处理 {taskList.Count} 条任务");
        }
    }
}
