using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository.Basic;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.Expired
{
    /// <summary>
    /// 券过期服务
    /// </summary>
    public class CouponExpiredTask
    {
        #region GetInstance
        private static Lazy<CouponExpiredTask> _lazy = new Lazy<CouponExpiredTask>(() => { return new CouponExpiredTask(); });
        public static CouponExpiredTask GetInstance
        {
            get { return _lazy.Value; }
        }
        private CouponExpiredTask() { }
        #endregion

        #region 初始化

        /// <summary>
        /// 卡券 - 异步仓储
        /// </summary>
        private static CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 卡券过期任务表，将到了过期时间的卡券全部过期掉 - 异步仓储
        /// </summary>
        private static CouponExpireTaskRepository CouponExpireTaskRep => RepositoryContainer.Resolve<CouponExpireTaskRepository>();

        /// <summary>
        /// 券过期后通知相关业务系统任务 - 异步仓储
        /// </summary>
        private CouponExpiredNoticeTaskRepositoryAsync ExpiredNoticeTaskRepAsync = RepositoryContainer.Resolve<CouponExpiredNoticeTaskRepositoryAsync>();

        /// <summary>
        /// 券生命周期 - 异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync CouponLifeRep => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        /// <summary>
        /// 券状态变更通知任务 - 异步仓储
        /// </summary>
        private CouponUseStateNotifyTaskRepositoryAsync CouponUSNTaskRep => RepositoryContainer.Resolve<CouponUseStateNotifyTaskRepositoryAsync>();
        
        /// <summary>
        /// 投放券渠道仓储
        /// </summary>
        private PutInChannelRepositoryAsync PutInChannelRepo => RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 1000;

        /// <summary>
        /// 批量过期卡券
        /// </summary>
        /// <param name="useFastPipeline">是否使用快速通道（true：快速通道-团购，false：普通-非团购）</param>
        /// <returns></returns>
        public async Task<JobResponse<string>> Expire()
        {
            int taskCount = await BatchExpire(DateTime.Now);
            return JobResponse.Ok(null, $"处理完成，本批次共处理 {taskCount} 条任务");
        }

        /// <summary>
        /// 批量过期卡券
        /// </summary>
        /// <param name="useFastPipeline">是否使用快速通道（true：快速通道-团购，false：普通-非团购）</param>
        /// <returns></returns>
        public async Task<JobResponse<string>> Expire(bool useFastPipeline = false)
        {
            var picids = await GetPutInChannelIdsAsync(useFastPipeline);
            int taskCount = await BatchExpire(DateTime.Now, picids);
            return JobResponse.Ok(null, $"处理完成，本批次共处理 {taskCount} 条任务");
        }

        private ConcurrentDictionary<string, List<long>> PutInChannelCacheValues = new ConcurrentDictionary<string, List<long>>();
        private DateTime PutInChannelCacheTime = DateTime.Now;
        /// <summary>
        /// 获取快慢通道的发券业务ID
        /// </summary>
        /// <param name="useFastPipeline"></param>
        /// <returns></returns>
        private async Task<List<long>> GetPutInChannelIdsAsync(bool useFastPipeline)
        {
            // 增加缓存
            var cacheKey = $"PutInChannelIdsCacheKey_{useFastPipeline}";
            if (PutInChannelCacheTime > DateTime.Now && PutInChannelCacheValues.TryGetValue(cacheKey, out var ids) && ids.Any())
            {
                return ids;
            }
            var channels = await PutInChannelRepo.GetListAsync();
            // 快速通道的枚举：团购、电商
            var fastChannelEnumValues = new List<CouponChangeChannelV2> { CouponChangeChannelV2.Groupbuy, CouponChangeChannelV2.ShoppingMall };
            if (useFastPipeline)
            {
                ids = channels.Where(x => fastChannelEnumValues.Contains(x.ChannelEnumValue)).Select(x => x.ID).ToList();
            }
            else
            {
                ids = channels.Where(x => !fastChannelEnumValues.Contains(x.ChannelEnumValue)).Select(x => x.ID).ToList();
                if (ids != null && !ids.Contains(0))
                {
                    ids.Add(0);
                }
            }
            PutInChannelCacheValues.TryAdd(cacheKey, ids);
            PutInChannelCacheTime = DateTime.Now.AddHours(1);
            return ids;
        }

        /// <summary>
        /// 按批次过期卡券
        /// </summary>
        /// <param name="overdueTime">过期时间</param>
        /// <param name="picids">发券业务ID列表</param>
        /// <param name="id">任务ID</param>
        /// <returns>是否需要再次执行（true：需要，false：不需要）</returns>
        private async Task<int> BatchExpire(DateTime overdueTime, List<long> picids = null, int pageSize = 1)
        {
            var taskList = picids != null
                ? await CouponExpireTaskRep.GetPending(overdueTime, picids, pageSize, LIMIT)
                : await CouponExpireTaskRep.GetPending(overdueTime, pageSize, LIMIT);
            if (taskList == null || taskList.Count == 0) { return 0; }

            var cviIDList = taskList.Select(x => x.CVIID).ToList();

            /**
             * 过期任务对应的卡券在执行过期操作时，分成以下几种情况：
             * 1. 已被当前任务过期掉的卡券
             * 2. 当前任务过期前就已经过期了的卡券
             * 3. 当前任务过期时，对应卡券处于不能过期的状态（冻结、作废 等）
             * 注：已过期的、已经超过了过期时间且未过期且不处于冻结状态的卡券，都不需要重复作过期任务了，直接将过期任务删除就行
             */

            //过期指定卡券
            await ExpireCoupon(cviIDList, overdueTime);

            #region 将不需要再执行的任务全部处理掉
            //成功过期卡券的任务ID集合（不需要再次执行了）
            List<long> task_OK_IDList = new List<long>();
            //执行失败的任务ID集合（之后可能会还会有执行的时候）
            List<long> task_NO_IDList = new List<long>();

            await TaskResultHandle(task_OK_IDList, task_NO_IDList, taskList, cviIDList, overdueTime);
            #endregion

            //完成本批次的过期任务
            await FinishTask(task_OK_IDList, task_NO_IDList);

            return taskList.Count;
        }

        #region 过期指定卡券
        /// <summary>
        /// 过期指定卡券
        /// </summary>
        /// <param name="cviIDList">卡券ID集合</param>
        /// <param name="overdueTime">过期时间</param>
        /// <returns></returns>
        private async Task ExpireCoupon(List<long> cviIDList, DateTime overdueTime)
        {
            var cviList = await CouponRepAsync.GetExpiredCouponByIDs(cviIDList, overdueTime);
            if (cviList == null || cviList.Count == 0)
            {
                return;
            }

            var cviID_expire_List = cviList.Select(x => x.ID).ToList();
            //将卡券过期掉
            await CouponRepAsync.ExpiredCoupon(cviID_expire_List, overdueTime);

            //券过期后续处理
            await CouponExpireFollowHandle(cviList);
        }

        /// <summary>
        /// 券过期后续处理
        /// </summary>
        /// <param name="cviList">券表信息</param>
        /// <returns></returns>
        public async Task CouponExpireFollowHandle(List<CardVoucherInfo> cviList)
        {
            //将已过期的券保存在任务表中，有部分业务系统需要推送通知
            await SaveExpiredCoupon(cviList);

            //将过期成功的券生成对应的生命周期并保存
            await SaveCouponLife(cviList);

            //保存券过期状态变更的通知任务
            await CouponUSNTaskRep.SaveCouponUseStateNotifyTask(cviList, Enum.CouponChangeType.Expire);
        }
        #endregion

        #region 任务执行结果分类
        /// <summary>
        /// 任务执行结果分类
        /// </summary>
        /// <param name="task_OK_IDList">成功的任务ID集合</param>
        /// <param name="task_NO_IDList">失败的任务ID集合</param>
        /// <param name="taskList">本批次任务集合</param>
        /// <param name="cviIDList">本批次任务对应的所有券ID集合</param>
        /// <param name="overdueTime">券过期时间</param>
        /// <returns></returns>
        private async Task TaskResultHandle(List<long> task_OK_IDList, List<long> task_NO_IDList
            , List<CouponExpireTask> taskList, List<long> cviIDList, DateTime overdueTime)
        {
            var cviAllList = await CouponRepAsync.GetListByIDs_Expire(cviIDList);
            var cviAllDic = cviAllList.ToDictionary(x => x.ID);
            foreach (var task in taskList)
            {
                //防止券表中有券数据被删除了，过期任务表中数据对不上
                if (!cviAllDic.ContainsKey(task.CVIID))
                {
                    task_OK_IDList.Add(task.ID);
                    continue;
                }

                var cvi = cviAllDic[task.CVIID];
                cvi.UseState = CouponBusiness.GetExpireState(cvi.UseState, cvi.OverdueTime);
                if (cvi.OverdueTime <= overdueTime && (cvi.UseState == Enum.UseCouponState.Used || cvi.UseState == Enum.UseCouponState.Abandoned
                    || cvi.UseState == Enum.UseCouponState.Expire || cvi.UseState == Enum.UseCouponState.GroupbuyCancel))
                {
                    task_OK_IDList.Add(task.ID);
                }
                else
                {
                    task_NO_IDList.Add(task.ID);
                }
            }
        }
        #endregion

        #region 完成本批次的过期任务
        /// <summary>
        /// 完成本批次的过期任务
        /// </summary>
        /// <param name="task_OK_IDList">执行成功的任务</param>
        /// <param name="task_NO_IDList">执行失败的任务</param>
        /// <returns></returns>
        private async Task FinishTask(List<long> task_OK_IDList, List<long> task_NO_IDList)
        {
            //将执行完成的任务删除
            if (task_OK_IDList != null && task_OK_IDList.Count > 0)
            {
                await CouponExpireTaskRep.DeleteByIDs(task_OK_IDList);
            }
            //将可能还要执行的任务打上标记
            if (task_NO_IDList != null && task_NO_IDList.Count > 0)
            {
                await CouponExpireTaskRep.UpdateProcessed(task_NO_IDList);
            }
        }
        #endregion

        #region 将已过期的券保存在任务表中，有部分业务系统需要推送通知
        /// <summary>
        /// 券过期通知业务需排除的发券渠道
        /// 因为此业务目前是专供团购使用，其他大批量发券渠道也会大批量过期券，导致团购发的券过期调用慢了，所以需要排除掉
        /// 9： 后台发券（CouponChangeChannelV2.MPSendCoupon）
        /// 22：后台发券（CouponChangeChannelV2.MarketingAutomationActive）
        /// 28：后台发券（CouponChangeChannelV2.MarketingAutomationActive_Group）
        /// </summary>
        private readonly List<long> expireNoticeExcludeList = new List<long>() { 9, 22, 28 };
        /// <summary>
        /// 需要券过期通知业务的发券渠道
        /// </summary>
        private readonly List<long> expireNoticeIncludeList = new List<long>() { 4 };
        /// <summary>
        /// 将已过期的券保存在任务表中，有部分业务系统需要推送通知
        /// 4 团购 CouponChangeChannelV2.Groupbuy
        /// </summary>
        /// <param name="couponList">已过期的券实体</param>
        /// <returns></returns>
        private async Task SaveExpiredCoupon(List<CardVoucherInfo> couponList)
        {
            
            if (couponList == null || couponList.Count == 0) { return; }

            List<CouponExpiredNoticeTask> cenTaskList = new List<CouponExpiredNoticeTask>();
            try
            {
                foreach (var coupon in couponList)
                {
                    //if (expireNoticeExcludeList.Contains(coupon.PutInChannelID)) { continue; }
                    if (!expireNoticeIncludeList.Contains(coupon.PutInChannelID)) { continue; }

                    cenTaskList.Add(new CouponExpiredNoticeTask()
                    {
                        MallID = coupon.MallID,
                        BussinessID = coupon.BussinessID,
                        CVIID = coupon.ID,
                        PutInChannelID = coupon.PutInChannelID,
                        TraceID = coupon.TraceID,
                        OverdueTime = coupon.OverdueTime
                    });
                }
                await ExpiredNoticeTaskRepAsync.AddBatch(cenTaskList);
            }
            catch { }
        }
        #endregion

        #region 生成过期成功的券的生命周期并保存
        /// <summary>
        /// 生成过期成功的券的生命周期并保存
        /// </summary>
        /// <param name="couponList">券列表</param>
        /// <returns></returns>
        private async Task SaveCouponLife(List<CardVoucherInfo> couponList)
        {
            if (couponList == null || couponList.Count == 0) { return; }

            var nowTime = DateTime.Now;
            List<CouponLifeCycle> couponyLifeList = new List<CouponLifeCycle>();
            try
            {
                foreach (var coupon in couponList)
                {
                    couponyLifeList.Add(new CouponLifeCycle()
                    {
                        MallID = coupon.MallID,
                        UserID = coupon.UserID,
                        ChangeType = Enum.CouponChangeType.Expire,
                        ChangeTime = nowTime,
                        ChangePlatform = Enum.CouponChangePlatformV2.Other,
                        CardVoucherInfoID = coupon.ID,
                        CardVoucherRuleID = coupon.CardVoucherRuleID,
                        ChangePeople = "自动过期"
                    });
                }
                await CouponLifeRep.AddList(couponyLifeList);
            }
            catch { }
        }
        #endregion
    }
}
