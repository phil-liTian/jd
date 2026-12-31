using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Service;
using MongoDB.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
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
        /// 卡券信息服务
        /// </summary>
        private static CardVoucherInfoService cviService = new CardVoucherInfoService();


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
        #endregion

        /// <summary>
        /// 每批次获取的数据量
        /// </summary>
        private const int LIMIT = 200;

        /// <summary>
        /// 批量过期卡券
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task Expire(int id = 0)
        {
            //过期时间
            DateTime overdueTime = DateTime.Now;
            //过期卡券
            for (int i = 0; i < 50000; i++)
            {
                bool isAgain = await BatchExpire(overdueTime);
                if (!isAgain) { break; }
            }
        }

        /// <summary>
        /// 按批次过期卡券
        /// </summary>
        /// <param name="overdueTime">过期时间</param>
        /// <param name="id">任务ID</param>
        /// <returns>是否需要再次执行（true：需要，false：不需要）</returns>
        private async Task<bool> BatchExpire(DateTime overdueTime, int pageSize = 1)
        {
            var taskList = await CouponExpireTaskRep.GetPending(overdueTime, pageSize, LIMIT);
            if (taskList == null || taskList.Count == 0) { return false; }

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

            System.Threading.Thread.Sleep(400);

            return taskList.Count >= LIMIT;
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
            var cviAllList = await CouponRepAsync.GetListByIDs(cviIDList);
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
        /// 将已过期的券保存在任务表中，有部分业务系统需要推送通知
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
                await CouponLifeRep.AddBatch(couponyLifeList);
            }
            catch { }
        }
        #endregion
    }
}
