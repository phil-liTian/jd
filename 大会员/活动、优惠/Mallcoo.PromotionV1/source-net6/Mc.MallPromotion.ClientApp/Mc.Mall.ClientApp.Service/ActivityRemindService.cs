using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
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
        /// 活动报名提醒记录
        /// </summary>
        private readonly ActSignRecordRepo actSignRecordRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityRemindService(PromotionRepo promotionRepo, PromotionCategoryRepo promotionCategoryRepo, ActivityRemindRepo activityRemindRepo, ActSignRecordRepo actSignRecordRepo)
        {
            this.promotionRepo = promotionRepo;
            this.promotionCategoryRepo = promotionCategoryRepo;
            this.activityRemindRepo = activityRemindRepo;
            this.actSignRecordRepo = actSignRecordRepo;
        }
        #endregion

        #region 报名开始提醒
        /// <summary>
        /// 报名开始提醒
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SignStartRemind(SignRemindRequest request, long userID)
        {
            var result = new ResponseModel();
            #region 参数判断
            if (request == null || request.MallID < 1 || request.PromotionID < 1 || userID < 1)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 没有授权 无须调用
            //if(string.IsNullOrEmpty(request.AuthApplyID))
            //{
            //    result.Code = Code.CodeEnum.Toast.GetValue();
            //    return result;
            //}
            #endregion

            #region 查询相关信息
            var activityEn = await promotionRepo.GetPromotionByID(id: request.PromotionID, mallId: request.MallID);
            if (activityEn == null)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (!activityEn.IsNeedSign)
            {
                result.Code = Code.CodeEnum.Toast.GetValue();
                result.Message = "无需报名的活动请走活动开始提醒";
                return result;
            }
            var isExists = await activityRemindRepo.IsExists(activityID: activityEn.ID, userID: userID, sessionID: 0, isTimely: false,
                                                             remindType: 1, isNeedSign: activityEn.IsNeedSign);
            if (isExists)
            {
                result.Code = Code.CodeEnum.Toast.GetValue();
                result.Message = "报名提醒已存在，无需再次提交";
                return result;
            }
            var categoryParentEn = await promotionCategoryRepo.GetParentCategory(mallId: request.MallID);
            if (categoryParentEn == null)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 增加提醒记录
            var time = activityEn.SignStartTime.Value;
            if (categoryParentEn.SendTimeType == 0)
            {
                #region 活动前多少小时
                var dayTime = 0 - categoryParentEn.PreHours;
                time = time.AddHours(dayTime);
                #endregion
            }
            else
            {
                #region 活动前多少天
                time = time.Date.AddDays(-categoryParentEn.PreDays);
                if (categoryParentEn.PreTime.HasValue)
                {
                    var parentPreTime = categoryParentEn.PreTime.Value;
                    time = time.AddHours(parentPreTime.Hour)
                               .AddMinutes(parentPreTime.Minute)
                               .AddSeconds(parentPreTime.Second);
                }
                #endregion
            }
            var remindEn = new ActivityRemind()
            {
                IsTimely = false,
                RemindType = 1,
                MallID = activityEn.MallID,
                ActivityID = activityEn.ID,
                IsNeedSign = activityEn.IsNeedSign,
                SessionID = 0,
                TotalCount = 1,
                RemindCount = 1,
                UserID = userID,
                EstimateTime = time,
                AuthApplyID = request.AuthApplyID,
                SignTime = activityEn.SignStartTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                SendTimeType = categoryParentEn.SendTimeType,
                PreDays = categoryParentEn.PreDays,
                PreTime = categoryParentEn.PreTime.HasValue ? categoryParentEn.PreTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                PreHours = categoryParentEn.PreHours
            };
            #endregion

            await activityRemindRepo.InsertAsync(entity: remindEn);

            return result;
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
        public async Task<ResponseModel> ActivityRemind(Promotion activityEn, long sessionID, long userID, bool isSuccess = true, int count = 1, DateTime? sendTime = null, string authApplyID = "")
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

        #region 无需报名活动开始提醒
        /// <summary>
        /// 无需报名活动开始提醒
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ActivityStartRemind(ActivityStartRemindRequest request, long userID)
        {
            var result = new ResponseModel();
            #region 没有授权 无须调用
            //if (string.IsNullOrEmpty(request.AuthApplyID))
            //{
            //    result.Code = Code.CodeEnum.Toast.GetValue();
            //    return result;
            //}
            #endregion
            #region 判断是否存在提醒数据
            var isExists = await activityRemindRepo.IsExists(activityID: request.PromotionID, userID: userID, sessionID: 0, isTimely: false,
                                                             remindType: 2, isNeedSign: false);
            if (isExists)
            {
                result.Code = Code.CodeEnum.RepeatSubmit.GetValue();
                result.Message = Code.CodeEnum.RepeatSubmit.GetDesc();
                return result;
            }
            #endregion

            #region 不存在则新增
            if (!isExists)
            {
                var activityEn = await promotionRepo.GetPromotionByID(id: request.PromotionID, mallId: request.MallID);
                if (activityEn == null)
                {
                    result.Code = Code.CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                var parentCategory = await promotionCategoryRepo.GetParentCategory(mallId: request.MallID);
                var time = DateTime.Now;
                if (parentCategory.SendTimeType == 0)
                {
                    #region 活动前多少小时
                    time = activityEn.StartTime.AddHours(-parentCategory.PreHours);
                    #endregion
                }
                else
                {
                    #region 活动前多少天
                    time = activityEn.StartTime.Date.AddDays(-parentCategory.PreDays);
                    if (parentCategory.PreTime.HasValue)
                    {
                        var parentPreTime = parentCategory.PreTime.Value;
                        time = time.AddHours(parentPreTime.Hour)
                                   .AddMinutes(parentPreTime.Minute)
                                   .AddSeconds(parentPreTime.Second);
                    }
                    #endregion
                }
                var remindEn = new ActivityRemind()
                {
                    IsTimely = false,
                    RemindType = 2,
                    MallID = request.MallID,
                    ActivityID = request.PromotionID,
                    IsNeedSign = false,
                    SessionID = 0,
                    UserID = userID,
                    EstimateTime = time,
                    TotalCount = 1,
                    RemindCount = 1,
                    AuthApplyID = request.AuthApplyID
                };
                await activityRemindRepo.InsertAsync(entity: remindEn);
            }
            #endregion

            return result;
        }
        #endregion

        #region 活动报名成功处理
        /// <summary>
        /// 活动报名成功处理
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="isRemind">是否提醒</param>
        public async Task SignSuccess(long mallId, long userId, bool isRemind)
        {
            // 判断是否有数据
            bool exists = await actSignRecordRepo.IsExists(userId, mallId);
            if (!exists)
            {
                // 没有数据则添加
                var record = new Mc.Mall.ClientApp.ActivityEntity.ActSignRecord
                {
                    UserID = userId,
                    MallID = mallId,
                    IsRemaind = isRemind,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                await actSignRecordRepo.Add(record);
            }
            else
            {
                // 有数据则更新提醒状态
                await actSignRecordRepo.UpdateRemaind(userId, mallId, isRemind);
            }
        }
        #endregion

    }
}
