using Mc.Promotion.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 提醒
    /// </summary>
    public class ActivityNoticeService
    {
        #region 仓储
        /// <summary>
        /// 活动仓储
        /// </summary>
        private readonly ActivityRepo activityRepo;
        /// <summary>
        /// 活动分类
        /// </summary>
        private readonly PromotionCategoryRepo categoryRepo;
        /// <summary>
        /// 活动场次
        /// </summary>
        private readonly PromotionSessionRepo sessionRepo;
        /// <summary>
        /// 提醒时间变更仓储
        /// </summary>
        private readonly ActivityNoticeRepo activityNoticeRepo;
        /// <summary>
        /// 提醒任务
        /// </summary>
        private readonly ActivityRemindRepo activityRemindRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityNoticeService(ActivityRepo activityRepo, PromotionCategoryRepo categoryRepo,
            PromotionSessionRepo sessionRepo, ActivityNoticeRepo activityNoticeRepo, ActivityRemindRepo activityRemindRepo)
        {
            this.activityNoticeRepo = activityNoticeRepo;
            this.activityRepo = activityRepo;
            this.categoryRepo = categoryRepo;
            this.sessionRepo = sessionRepo;
            this.activityRemindRepo = activityRemindRepo;
        }
        #endregion

        #region HangFire调用

        public async Task Execcute()
        {
            // 获取当前时间的天数戳
            var executeTimeDay = Convert.ToInt64(Math.Floor(DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalDays));
            var isExists= await activityNoticeRepo.IsExists(executeTimeDay);
            if(!isExists)
            {
                return;
            }
            var noticeEn = await activityNoticeRepo.GetNotice(executeTimeDay: executeTimeDay);
            if (noticeEn == null)
                return;
            #region 判断修改的数据是否与最开始一致，若一致则不需要处理
            if(noticeEn.FirstPreDays==noticeEn.PreDays && noticeEn.FirstPreHours == noticeEn.PreHours &&
               noticeEn.FirstPreTime == noticeEn.PreTime && noticeEn.FirstSendTimeType == noticeEn.SendTimeType)
            {
                // 无需处理更改状态
                await activityNoticeRepo.NotExcute(id: noticeEn.ID,mess: "修改前与多次修改后一致无需处理");
                return;
            }
            #endregion

            #region 变更的-查有效的
            var remindList = await activityRemindRepo.GetMallActivityNoticeList(mallId: noticeEn.MallID);
            if(remindList == null || remindList.Count < 1)
            {
                await activityNoticeRepo.FailTask(id: noticeEn.ID, mess: "没有相关的推送数据");
                return;
            }
            #endregion

            #region 查询相关数据
            var activityCategoryEn = await categoryRepo.GetParentCategory(mallid: noticeEn.MallID);
            if(activityCategoryEn == null)
            {
                await activityNoticeRepo.FailTask(id: noticeEn.ID, mess: "分类不存在");
                return;
            }
            var activityIDList = remindList.Select(o => o.ActivityID).ToList();
            var sessionIDList = remindList.Select(o => o.SessionID).ToList();
            var activityList = await activityRepo.GetActivityList(idList: activityIDList);
            if(activityList == null)
            {
                await activityNoticeRepo.FailTask(id: noticeEn.ID, mess: "找不到活动数据");
                return;
            }
            var sessionList = await sessionRepo.GetSessionList(idList: sessionIDList);
            #endregion

            #region 循环修改推送时间数据
            Mall.Entity.Promotion promotionEn;
            Mall.Entity.PromotionSession sessionEn;
            foreach (var item in remindList)
            {
                promotionEn = activityList.Find(x => x.ID == item.ActivityID);
                if (promotionEn != null)
                {
                    #region 报名开始提醒
                    if (item.RemindType == 1)
                    {
                        if (promotionEn.IsNeedSign)
                        {
                            var pushTime = GetPushTime(category: activityCategoryEn, startTime: promotionEn.SignStartTime.Value);
                            await activityRemindRepo.ModifyPushTime(id: item.ID, pushTime: pushTime, mess: $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}任务修改推送时间");
                        }
                    }
                    #endregion

                    #region 活动开始提醒
                    else if (item.RemindType == 2)
                    {
                        #region 不需要报名的活动
                        if (!item.IsNeedSign)
                        {
                            var pushTime = GetPushTime(category: activityCategoryEn, startTime: promotionEn.StartTime);
                            await activityRemindRepo.ModifyPushTime(id: item.ID, pushTime: pushTime, mess: $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}任务修改推送时间");
                        }
                        #endregion
                        #region 需要报名活动
                        else
                        {
                            if (item.SessionID > 0)
                            {
                                sessionEn = sessionList.Find(x => x.ID == item.SessionID);
                                if(sessionEn!=null)
                                {
                                    var pushTime = GetPushTime(category: activityCategoryEn, startTime: sessionEn.EnterStartTime);
                                    await activityRemindRepo.ModifyPushTime(id: item.ID, pushTime: pushTime, mess: $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}任务修改推送时间");
                                }
                            }
                        }
                        #endregion
                    }
                    #endregion
                }
            }
            #endregion

            #region 此任务执行完成
            await activityNoticeRepo.CompleteTask(id: noticeEn.ID, mess: "执行完成");
            #endregion

        }

        #endregion

        #region 获取时间
        private DateTime GetPushTime(Mall.Entity.PromotionCategory category,DateTime startTime)
        {
            if(category.SendTimeType == 0)
            {
                startTime = startTime.AddHours(-category.PreHours);
            }
            else
            {
                startTime = startTime.Date.AddDays(-category.PreDays);
                if(category.PreTime.HasValue)
                {
                    var preTime = category.PreTime.Value;
                    startTime = startTime.AddHours(preTime.Hour)
                                         .AddMinutes(preTime.Minute)
                                         .AddSeconds(preTime.Second);
                }
            }
            return startTime;
        }
        #endregion


    }
}
