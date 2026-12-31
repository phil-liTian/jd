using Mc.Mall.Entity;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 活动提醒【通知类】【活动消息通知功能优化需求-7559】
    /// </summary>
    public class ActivityRemindService
    {
        #region 仓储与构造
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;
        /// <summary>
        /// 活动分类
        /// </summary>
        private readonly PromotionCategoryRepo promotionCategoryRepo;
        /// <summary>
        /// 活动提醒
        /// </summary>
        private readonly ActivityRemindRepo activityRemindRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityRemindService(PromotionRepo promotionRepo, PromotionCategoryRepo promotionCategoryRepo, ActivityRemindRepo activityRemindRepo)
        {
            this.promotionRepo = promotionRepo;
            this.promotionCategoryRepo = promotionCategoryRepo;
            this.activityRemindRepo = activityRemindRepo;
        }
        #endregion

        #region 活动提醒【活动开始、报名成功、报名失败】
        /// <summary>
        /// 活动提醒【报名成功[活动开始]、报名失败】
        /// </summary>
        /// <param name="activityEn">活动数据</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="isSuccess">是否报名成功</param>
        /// <param name="count">报名成功时使用【场次报名成功次数】</param>
        /// <returns></returns>
        public async Task<ResponseModel> ActivityRemind(Mc.Mall.Entity.Promotion activityEn, long sessionID, long userID, bool isSuccess = true, int count = 1, DateTime? sendTime = null, string authApplyID = "")
        {
            var result = new ResponseModel();
            bool isTimely = true; // 是否及时通知
            int remindType = 0;  //提醒类型【1、报名开始提醒；2、活动开始提醒；3、报名成功提醒；4、报名失败提醒；】
            #region 报名失败
            if (!isSuccess)
            {
                isTimely = true;
                remindType = 4;
            }
            #endregion
            #region 报名成功
            else
            {
                isTimely = true;
                remindType = 3;
            }
            #endregion

            // 报名成功与失败直接增加数据 任务推送
            var remindEn = new ActivityRemind()
            {
                IsTimely = isTimely,
                RemindType = remindType,
                MallID = activityEn.MallID,
                ActivityID = activityEn.ID,
                IsNeedSign = activityEn.IsNeedSign,
                SessionID = sessionID,
                UserID = userID,
                AuthApplyID = authApplyID
            };
            await activityRemindRepo.InsertAsync(entity: remindEn);

            #region 报名成功的情况下需要活动场次开始提醒
            if (isSuccess)
            {
                isTimely = false;
                remindType = 2;
                var isExists = await activityRemindRepo.IsExists(activityID: activityEn.ID, userID: userID, sessionID: sessionID, isTimely: isTimely,
                                                             remindType: remindType, isNeedSign: activityEn.IsNeedSign);
                if (!isExists)
                {
                    remindEn = new ActivityRemind()
                    {
                        IsTimely = isTimely,
                        RemindType = remindType,
                        MallID = activityEn.MallID,
                        ActivityID = activityEn.ID,
                        IsNeedSign = activityEn.IsNeedSign,
                        SessionID = sessionID,
                        UserID = userID,
                        EstimateTime = sendTime,
                        TotalCount = count,
                        RemindCount = count,
                        AuthApplyID = authApplyID
                    };
                    await activityRemindRepo.InsertAsync(entity: remindEn);
                }
                else
                {
                    // 新增 默认成功
                    await activityRemindRepo.PlusSuccessCount(activityID: activityEn.ID, userID: userID, sessionID: sessionID, count: count);
                }
            }
            #endregion

            return result;
        }
        #endregion

        #region 减少活动开始提醒成功次数
        /// <summary>
        /// 减少活动开始提醒成功次数
        /// </summary>
        /// <param name="activityID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="count">报名成功次数</param>
        /// <returns></returns>
        public async Task<ActivityRemind> ReduceSuccessCount(long activityID, long userID, long sessionID, int count = -1)
        {
            return await activityRemindRepo.ReduceSuccessCount(activityID: activityID, userID: userID, sessionID: sessionID, count: count);
        }
        #endregion

        #region 根据条件查询活动开始提醒数据
        /// <summary>
        /// 根据条件查询活动开始提醒数据
        /// </summary>
        /// <param name="activityID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <returns></returns>
        public async Task<ActivityRemind> GetRemind(long activityID, long userID, long sessionID)
        {
            return await activityRemindRepo.GetRemind(activityID: activityID, userID: userID, sessionID: sessionID);
        }
        #endregion

        #region 更改为执行完成
        /// <summary>
        /// 更改为执行完成
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task CompleteTask(long id)
        {
            await activityRemindRepo.CompleteTask(id);
        }
        #endregion

    }
}
