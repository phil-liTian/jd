using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券状态变更通知任务 - 仓储
    /// </summary>
    public class CouponUseStateNotifyTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponUseStateNotifyTask, string>
    {
        #region 获取一批待处理的任务
        private readonly List<CouponChangeType> changeTypeLarges = new List<CouponChangeType>() { CouponChangeType.Receive, CouponChangeType.Expire };
        private readonly List<CouponChangeType> changeTypeQuick = new List<CouponChangeType>() { CouponChangeType.Use, CouponChangeType.CancelVerification, CouponChangeType.ReturnCoupon };
        /// <summary>
        /// 获取一批待处理的任务（大量处理）
        /// </summary>
        /// <returns></returns>
        public async Task<List<CouponUseStateNotifyTask>> GetPendingLarge(int limit)
        {
            var filter = Filter.Where(x => x.CVIID >= 0 && changeTypeLarges.Contains(x.ChangeType));
            return await GetListAsync(filter: filter, limit: limit);
        }

        /// <summary>
        /// 获取一批待处理的任务（快速处理）
        /// </summary>
        /// <returns></returns>
        public async Task<List<CouponUseStateNotifyTask>> GetPendingQuick(int limit)
        {
            var filter = Filter.Where(x => x.CVIID >= 0 && changeTypeQuick.Contains(x.ChangeType));
            return await GetListAsync(filter: filter, limit: limit);
        }
        #endregion

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="ids">任务主键集合</param>
        /// <returns></returns>
        public async Task Finish(IEnumerable<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            await DeleteManyAsync(filter);
        }
        #endregion

        #region 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        /// <summary>
        /// 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        /// </summary>
        /// <param name="couponList">需要通知的券基本信息集合</param>
        /// <param name="changeType">变更类型</param>
        /// <returns></returns>
        public async Task SaveCouponUseStateNotifyTask(List<CardVoucherInfo> couponList, CouponChangeType changeType)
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
            await InsertBatchAsync(couponUseStateNotifyList);
        }
        #endregion
    }
}
