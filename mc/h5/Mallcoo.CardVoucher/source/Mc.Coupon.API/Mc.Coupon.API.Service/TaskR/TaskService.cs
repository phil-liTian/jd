using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.Repository.TaskR;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// 任务service
    /// </summary>
    public class TaskService
    {
        #region GetInstance
        private static Lazy<TaskService> _lazy = new Lazy<TaskService>(() => { return new TaskService(); });
        public static TaskService GetInstance
        {
            get { return _lazy.Value; }
        }
        private TaskService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券过期后通知相关业务系统任务
        /// </summary>
        private CouponExpiredNoticeTaskRepositoryAsync ExpiredNoticeTaskRepAsync => RepositoryContainer.Resolve<CouponExpiredNoticeTaskRepositoryAsync>();

        /// <summary>
        /// 券状态变更通知任务 - 仓储
        /// </summary>
        private CouponUseStateNotifyTaskRepositoryAsync CouponUseStateNotifyTaskRepAsync => RepositoryContainer.Resolve<CouponUseStateNotifyTaskRepositoryAsync>();
        #endregion

        #region 将已过期的券保存到推送通知任务表中
        /// <summary>
        /// 将已过期的券保存到推送通知任务表中
        /// </summary>
        /// <param name="couponList">已过期的卡券列表</param>
        /// <returns></returns>
        public async Task SaveExpiredCouponTask(List<CardVoucherInfo> couponList)
        {
            if (couponList == null || couponList.Count == 0) { return; }

            List<CouponExpiredNoticeTask> cenTaskList = new List<CouponExpiredNoticeTask>();
            try
            {
                foreach (var cvi in couponList)
                {
                    cenTaskList.Add(new CouponExpiredNoticeTask()
                    {
                        MallID = cvi.MallID,
                        BussinessID = cvi.BussinessID,
                        CVIID = cvi.ID,
                        PutInChannelID = cvi.PutInChannelID,
                        TraceID = cvi.TraceID,
                        OverdueTime = cvi.OverdueTime
                    });
                }
                await ExpiredNoticeTaskRepAsync.InsertBatchAsync(cenTaskList);
            }
            catch { }
        }
        #endregion

        #region 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        /// <summary>
        /// 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        /// </summary>
        /// <param name="couponList">需要通知的券基本信息集合</param>
        /// <param name="changeType">变更类型</param>
        /// <returns></returns>
        public async Task SaveCouponUseStateNotityTask(List<CardVoucherInfo> couponList, CouponChangeType changeType)
        {
            if (couponList == null || couponList.Count == 0) { return; }

            List<CouponUseStateNotifyTask> couponUseStateNotifyList = new List<CouponUseStateNotifyTask>();
            foreach (var cvi in couponList)
            {
                couponUseStateNotifyList.Add(new CouponUseStateNotifyTask()
                {
                    MallID = cvi.MallID,
                    CVIID = cvi.ID,
                    ChangeType = changeType
                });
            }
            try
            {
                await CouponUseStateNotifyTaskRepAsync.AddBatch(couponUseStateNotifyList);
            }
            catch { }
        }
        #endregion
    }
}
