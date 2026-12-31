using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository.Basic;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.CouponCenter;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.CardVoucher.TS.Service.Config;
using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.UseStateNotifyService
{
    /// <summary>
    /// 券状态变更通知
    /// </summary>
    public class UseStateNotifyService
    {
        #region GetInstance
        private static Lazy<UseStateNotifyService> _lazy = new Lazy<UseStateNotifyService>(() => { return new UseStateNotifyService(); });
        public static UseStateNotifyService GetInstance => _lazy.Value;
        private UseStateNotifyService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券状态变更通知任务 - 仓储
        /// </summary>
        private CouponUseStateNotifyTaskRepositoryAsync useStateNotifyTaskRepAsync => RepositoryContainer.Resolve<CouponUseStateNotifyTaskRepositoryAsync>();

        /// <summary>
        /// 券 - 仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync couponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 投放渠道仓储
        /// </summary>
        private PutInChannelRepositoryAsync putInChannelRepAsync => RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();
        #endregion

        #region 券节点变更通知任务推入Hangfire
        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 2000;

        /// <summary>
        /// 每次写入hangfire的任务数量
        /// </summary>
        private const int TO_HANGFIRE_COUNT = 20;

        /// <summary>
        /// 券节点变更通知任务推入Hangfire
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> ToHangfire()
        {
            #region 获取一批待执行的任务
            List<CouponUseStateNotifyTask> taskList = await useStateNotifyTaskRepAsync.GetBatchWait(LIMIT);
            if (taskList == null || taskList.Count == 0) { return JobResponse.Ok(null, "暂无待处理任务"); }
            #endregion

            //将任务推入hangfire
            List<CouponUseStateNotifyTask> successTaskList = SendToHangfire(taskList);

            #region 标记已处理的任务数据
            if (successTaskList.Count > 0)
            {
                await useStateNotifyTaskRepAsync.PressIn(successTaskList.Select(x => x.ID));
            }
            #endregion

            return JobResponse.Ok(null, string.Format("任务处理完成，本次共处理{0}条", successTaskList.Count));
        }

        /// <summary>
        /// 将任务写入hangfire
        /// </summary>
        /// <param name="taskList">待处理任务集合</param>
        /// <returns></returns>
        private List<CouponUseStateNotifyTask> SendToHangfire(List<CouponUseStateNotifyTask> taskList)
        {
            List<CouponUseStateNotifyTask> successTaskList = new List<CouponUseStateNotifyTask>(taskList.Count);

            //按照 CouponChangeType 分组，然后每组中再把任务分批次
            var taskLookup = taskList.ToLookup(x => x.ChangeType);
            foreach (var lookUp in taskLookup)
            {
                List<CouponUseStateNotifyTask> oneBatchList = new List<CouponUseStateNotifyTask>(TO_HANGFIRE_COUNT);
                List<CouponUseStateNotifyTask> list = lookUp.ToList();
                for (int i = 0; i < list.Count - 1; i++)
                {
                    oneBatchList.Add(list[i]);
                    #region 达到指定数量或者已经是最后一批，则将其推入hangfire
                    int lastI = (list.Count - 1); //当前循环中最后一个 i 的值
                    if (oneBatchList.Count >= TO_HANGFIRE_COUNT || i == lastI)
                    {
                        var result = StagingServiceFactory.Instance.Send(new StagingRequestString()
                        {
                            AppID = ServiceConfig.Hangfire_AppID_UseStateNotifyTask,
                            RouteUrl = ServiceConfig.Hangfire_Route_UseStateNotifyTask,
                            Data = string.Join(";", oneBatchList.Select(x => x.ID)),
                            Suffix = lookUp.Key.ToString()
                        });
                        if (result)
                        {
                            successTaskList.AddRange(oneBatchList);
                        }

                        //重新进行同步
                        oneBatchList = new List<CouponUseStateNotifyTask>();
                    }
                    #endregion
                }
            }

            return successTaskList;
        }
        #endregion

        #region 发送通知
        /// <summary>
        /// 发送通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> Notify(JobRequestString request)
        {
            #region 获取对应任务数据
            CouponUseStateNotifyTask task = await useStateNotifyTaskRepAsync.GetByLock(request.Data);
            if (task == null) { return await TaskExistsHandle(request.Data); }
            #endregion

            #region 获取相关数据
            CardVoucherInfo coupon = await couponRepAsync.GetByID(task.CVIID);
            CouponChangeChannelV2 changeChannel = await GetChangeChannel(coupon.PutInChannelID);
            #endregion

            //执行任务
            JobResponse<string> response = await UseStateNotifyFactory.Get(task.ChangeType).Notify(task, coupon, changeChannel);

            //完成任务
            await useStateNotifyTaskRepAsync.Finish(task.ID);

            //返回任务执行结果
            return response;
        }

        #region 没有锁定到的任务返回结果处理
        /// <summary>
        /// 没有锁定到的任务返回结果处理
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private async Task<JobResponse<string>> TaskExistsHandle(string taskID)
        {
            bool taskExists = await useStateNotifyTaskRepAsync.ExistsByID(taskID);
            if (taskExists)
            {
                //如果任务还存在，则表示已经被锁住了，本次无法执行
                return JobResponse.Bad(taskID, "任务已锁住，本次无法执行");
            }
            else
            {
                return JobResponse.Ok(taskID, "未找到到对应任务，直接完成");
            }
        }
        #endregion

        #region 获取券对应渠道
        /// <summary>
        /// 获取券对应渠道
        /// </summary>
        /// <param name="picID"></param>
        /// <returns></returns>
        private async Task<CouponChangeChannelV2> GetChangeChannel(long picID)
        {
            PutInChannel pic = await putInChannelRepAsync.Get(picID);
            if (pic == null)
            {
                return CouponChangeChannelV2.None;
            }

            return pic.ChannelEnumValue;
        }
        #endregion

        #endregion
    }
}
