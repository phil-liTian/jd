using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Promotion.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动报名单自动处理程序（处理各种有问题的活动报名单）
    /// </summary>
    public class PromotionSignTaskService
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

        private static BonusReturnRepo bonusReturnRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<BonusReturnRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 处理各种有问题的报名单
        /// </summary>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task PromotionSignJob()
        {
            var nowTime = DateTime.Now;
            /*
             * 需要服务来处理的报名单至少需要包含以下几种情况
             * 1. 报名单状态是冻结
             * 2. 报名时间距离当前时间至少有五分钟以上（防止服务处理掉正在生成的报名单）
             */
            var promotionSignList = await promotionSignRepo.GetListAsync(x => x.Status == Status.Freezed && x.Version != 2 && x.SignTime <= nowTime.AddMinutes(-5));
            if (promotionSignList != null && promotionSignList.Count > 0)
            {
                foreach (var ps in promotionSignList)
                {
                    //如果扣减过积分，则需要还。如果没有扣减过，则直接将此报名单处理掉
                    await Activity_JF_Return(ps);
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == ps.ID, PromotionSignRepo.Update.Set(x => x.Status, Status.Deleted));
                }
            }
        }

        /// <summary>
        /// 将归还报名时扣除的积分加入积分退还任务表中
        /// </summary>
        /// <param name="ps">报名单实体</param>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task Activity_JF_Return(PromotionSign ps)
        {
            //如果扣减过积分，则需要还回去
            if (ps != null && ps.DeductionBonus > 0)
            {
                int bonusAction = (int)ClientUser.Enum.BonusAction.Activity_Redu_Return;
                BonusReturn br = new BonusReturn()
                {
                    Bonus = ps.DeductionBonus,
                    BonusAction = bonusAction,
                    BonusTime = DateTime.Now,
                    IdentityID = ps.IdentityID,
                    MallID = ps.MallID,
                    Reason = "活动报名失败回退积分",
                    UserID = ps.UID
                };
                await bonusReturnRepo.InsertAsync(br);
            }
        }
    }
}
