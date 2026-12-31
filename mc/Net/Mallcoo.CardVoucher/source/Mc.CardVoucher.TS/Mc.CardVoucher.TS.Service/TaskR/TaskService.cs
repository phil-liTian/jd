using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.CardVoucher.TS.Service.Config;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.TaskR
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
        /// 券状态变更通知任务 - 仓储
        /// </summary>
        private CouponUseStateNotifyTaskRepositoryAsync CouponUseStateNotifyTaskRepAsync => RepositoryContainer.Resolve<CouponUseStateNotifyTaskRepositoryAsync>();

        /// <summary>
        /// 券状态变更通知任务 - 仓储 - 定制
        /// </summary>
        private CouponUseStateNotifyCustomTaskRepository CouponUseStateNotifyCustomTaskRepAsync => RepositoryContainer.Resolve<CouponUseStateNotifyCustomTaskRepository>();
        #endregion

        #region 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        /// <summary>
        /// 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        /// </summary>
        /// <param name="couponList">需要通知的券基本信息集合</param>
        /// <param name="changeType">变更类型</param>
        /// <returns></returns>
        public async Task SaveCouponUseStateNotityTask(List<CardVoucherInfo> couponList, CouponChangeType changeType
            , CouponChangeChannelV2 changeChannel = CouponChangeChannelV2.None)
        {
            if (couponList == null || couponList.Count == 0) { return; }

            List<CouponUseStateNotifyTask> couponUseStateNotifyList = new List<CouponUseStateNotifyTask>();
            foreach (var cvi in couponList)
            {
                couponUseStateNotifyList.Add(new CouponUseStateNotifyTask()
                {
                    MallID = cvi.MallID,
                    CVIID = cvi.ID,
                    ChangeType = changeType,
                    ChangeChannel = changeChannel
                });
            }
            await CouponUseStateNotifyTaskRepAsync.AddBatch(couponUseStateNotifyList);
        }


        /// <summary>
        /// 将状态变更需要通知的券保存到 券状态变更通知任务表 中 - 定制（即时通知）
        /// </summary>
        /// <param name="couponList">需要通知的券基本信息集合</param>
        /// <param name="changeType">变更类型</param>
        /// <returns></returns>
        public async Task SaveCouponUseStateNotityTaskCustom(List<CardVoucherInfo> couponList, CouponChangeType changeType
            , CouponChangeChannelV2 changeChannel = CouponChangeChannelV2.None)
        {
            if (couponList == null || couponList.Count == 0) { return; }
            if (ServiceConfig.CustomSendMQMallIDList.Count == 0 && ServiceConfig.CustomSendMQTypeList.Count == 0) { return; }

            var customCouponList = couponList
                .Where(x => ServiceConfig.CustomSendMQMallIDList.Contains(x.MallID) && ServiceConfig.CustomSendMQTypeList.Contains((long)x.Type))
                .ToList();
            if (customCouponList.Count == 0)
            {
                return;
            }

            List<CouponUseStateNotifyCustomTask> couponUseStateNotifyList = new List<CouponUseStateNotifyCustomTask>();
            foreach (var cvi in customCouponList)
            {
                couponUseStateNotifyList.Add(new CouponUseStateNotifyCustomTask()
                {
                    MallID = cvi.MallID,
                    CVIID = cvi.ID,
                    ChangeType = changeType,
                    ChangeChannel = changeChannel
                });
            }
            await CouponUseStateNotifyCustomTaskRepAsync.AddBatch(couponUseStateNotifyList);
        }
        #endregion
    }
}
