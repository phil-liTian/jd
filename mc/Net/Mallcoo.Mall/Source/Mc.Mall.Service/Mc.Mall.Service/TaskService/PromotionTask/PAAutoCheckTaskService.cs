using Mc.Mall.Enum;
using Mc.Mall.Repository;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.PromotionTask
{
    /// <summary>
    /// 活动报名自动审核（如果后台设置了超过某个时间自动审核，则会在此处理）
    /// </summary>
    class PAAutoCheckTaskService
    {
        #region 仓储
        private static PromotionSignRepo promotionSignRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }

        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        #endregion

      

        /// <summary>
        /// 执行job
        /// </summary>
        /// <returns></returns>
        public static async Task PAAutoCheckJob()
        {
         
            var nowTime = DateTime.Now;
            /*
             * 需要执行自动审核的活动至少需要满足以下几个基本条件
             * 1. 状态是正常的
             * 2. 需要报名且需要审核报名的
             * 3. 有设置自动不通过时间且当前已经过了自动不通过时间的
             * 4. 活动还未结束或者活动结束时间距离当前时间不超过两个小时的
             */
            var promotionList = await promotionRepo.GetListAsync(x => x.Status == Status.Normal && x.Version!=2 && x.IsAudit && x.IsNeedSign && (x.NoPassTime != null && x.NoPassTime < nowTime) && (x.EndTime > nowTime.AddHours(-2)));

            if (promotionList != null && promotionList.Count > 0)
            {
                var promotionIDList = promotionList.Select(x => x.ID);
                //获取其对应的所有活动报名信息（待审核且没有被自动审核过的报名且报名时间距离当前时间在五分钟之后的报名）
                var promotionSignList = await promotionSignRepo.GetListAsync(x => x.Status == Status.Normal && promotionIDList.Contains(x.PromotionID) && x.AuditStatus == AuditStatus.NotAudit && !x.IsAutoCheck && x.SignTime <= nowTime.AddMinutes(-2));
                if (promotionSignList != null && promotionSignList.Count > 0)
                {
                    foreach (var ps in promotionSignList)
                    {
                        //如果扣减过积分，则需要还。
                        await PromotionSignTaskService.Activity_JF_Return(ps);
                        //加上x.AuditStatus == AuditStatus.NotAudit是防止在进行自动审核时，后台手动对该报名进行了审核（保证原子性）
                        await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == ps.ID && x.AuditStatus == AuditStatus.NotAudit, PromotionSignRepo.Update.Set(x => x.AuditStatus, AuditStatus.AuditNo).Set(x => x.AuditTime, nowTime).Set(x => x.AuditOperator, "自动审核").Set(x => x.IsAutoCheck, true));
                    }
                }
            }
        }
    }
}
