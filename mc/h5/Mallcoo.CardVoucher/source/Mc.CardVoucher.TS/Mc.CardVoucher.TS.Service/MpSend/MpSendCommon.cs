using Mc.CardVoucher.Entity;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.CardVoucher.TS.Service.Config;
using Mc.CardVoucher.TS.Service.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Models;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.MpSend
{
    /// <summary>
    /// 后台发券通用方法类
    /// </summary>
    internal class MpSendCommon
    {
        #region Init
        /// <summary>
        /// 后台发券调用发券接口请求任务表 - 异步仓储
        /// </summary>
        private MPSendRequestTaskRepositoryAsync mpsrTaskRepAsync => RepositoryContainer.Resolve<MPSendRequestTaskRepositoryAsync>();
        #endregion


        #region 将待调用发券接口的任务写入hangfire中
        /// <summary>
        /// 将待调用发券接口的任务写入hangfire中
        /// </summary>
        /// <param name="mpsrTaskList"></param>
        internal async Task AddToHangfire(List<MPSendRequestTask> mpsrTaskList)
        {
            List<StagingRequestString> hfRequests = new List<StagingRequestString>(mpsrTaskList.Count);
            TSPAggregateSendResult<string> sendBatchResult = null;
            foreach (var mpsrTask in mpsrTaskList)
            {
                hfRequests.Add(new StagingRequestString()
                {
                    AppID = ServiceConfig.Hangfire_AppID_MPSendRequestTask,
                    RouteUrl = ServiceConfig.Hangfire_Route_MPSendRequestTask,
                    MallID = mpsrTask.MallID,
                    Data = mpsrTask.ID
                });
            }
            try
            {
                //将任务批量写入hangfire中
                sendBatchResult = await Mc.HF.Staging.Client.Factories.StagingServiceFactory.Instance.SendBatchAsync(hfRequests);
            }
            catch (Exception ex)
            {
                LogUtil.GetInstance.LogError(ex.ToString());
            }

            //推送结果处理
            await HandlePushResult(mpsrTaskList, sendBatchResult);
        }

        /// <summary>
        /// 推送结果处理
        /// </summary>
        /// <param name="mpsrTaskList"></param>
        /// <param name="sendBatchResult"></param>
        /// <returns></returns>
        private async Task HandlePushResult(List<MPSendRequestTask> mpsrTaskList, TSPAggregateSendResult<string> sendBatchResult)
        {
            #region 推送到hangfire中成功的任务处理
            if (sendBatchResult != null && sendBatchResult.IsSuccess)
            {
                IEnumerable<string> successMPSRIds = mpsrTaskList.Select(x => x.ID);
                await mpsrTaskRepAsync.PushToHFSuccess(successMPSRIds);
            }
            #endregion

            #region 推入hangfire失败的任务标记，之后由其它任务重新推入
            IEnumerable<string> failMPSRIds = null;
            //如果没有推送结果返回值，则表示所有都推送失败了
            if (sendBatchResult == null)
            {
                failMPSRIds = mpsrTaskList.Select(x => x.ID);
            }
            else
            {
                if (sendBatchResult.GetFailedRequests() != null)
                {
                    failMPSRIds = sendBatchResult.GetFailedRequests().Select(x => x.Data);
                }
            }
            if (failMPSRIds != null && failMPSRIds.Count() > 0)
            {
                await mpsrTaskRepAsync.PushToHFError(failMPSRIds);
            }
            #endregion
        }
        #endregion
    }
}
