using Mc.Custom.Entity.Survey;
using Mc.Custom.Enum;
using Mc.Custom.Enum.Survey;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.Survey;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class SurveyBusiness
    {
        private static SurveyActivityRepository surveyActivityRepository => RepositoryContainer.Resolve<SurveyActivityRepository>();

        private static AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        private static SurveyRecordRepository surveyRecordRepository => RepositoryContainer.Resolve<SurveyRecordRepository>();

        private static SurveyGroupActivityRepository surveyGroupActivityRepository => RepositoryContainer.Resolve<SurveyGroupActivityRepository>();
        /// <summary>
        /// 生成活动编码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<string> GenerateActivityNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("SurveyActivity", "ActivityNo", mallID);
        }
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<SurveyActivity>>> GetSurveyActivityList(long mallId, string name,string SurveyID,SurveyStatus? status, DateTime? startTime, DateTime? endTime, int pageIndex = 0, int pageSize = 10)
        {
            var filter = SurveyActivityRepository.Filter.Where(e => e.MallID == mallId);
            if (!string.IsNullOrEmpty(name))
            {
                filter = SurveyActivityRepository.Filter.And(filter, SurveyActivityRepository.Filter.Where(e => e.SurveyName.Contains(name)));
            }
            if (!string.IsNullOrEmpty(SurveyID))
            {
                filter = SurveyActivityRepository.Filter.And(filter, SurveyActivityRepository.Filter.Where(e => e.SurveyId == SurveyID));
            }
            if (status.HasValue)
            {
                filter = SurveyActivityRepository.Filter.And(filter, SurveyActivityRepository.Filter.Where(e => e.Status == status));
            }
            if (startTime.HasValue)
            {
                filter = SurveyActivityRepository.Filter.And(filter, SurveyActivityRepository.Filter.Where(e => e.StartTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = SurveyActivityRepository.Filter.And(filter, SurveyActivityRepository.Filter.Where(e => e.EndTime <= endTime));
            }
            if (pageIndex == 0)
            {
                var allList = await surveyActivityRepository.GetListAsync(filter, sort: SurveyActivityRepository.Sort.Descending(e => e.Status).Descending(e => e.UpdateTime));
                return new Tuple<long, List<SurveyActivity>>(0, allList);
            }
            var count = await surveyActivityRepository.CountAsync(filter);
            var list = await surveyActivityRepository.GetListAsync(filter, sort: SurveyActivityRepository.Sort.Descending(e => e.Status).Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<SurveyActivity>>(count, list);
        }
        /// <summary>
        /// 问卷活动详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<SurveyActivity> GetSurveyActivityById(long id)
        {
            return await surveyActivityRepository.GetAsync(e => e.ID == id);
        }
        /// <summary>
        /// 更新问卷配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Update(SurveyActivity model)
        {
            await surveyActivityRepository.UpdateOneAsync(e => e.ID == model.ID, model);
        }
        /// <summary>
        /// 新增问卷
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Insert(SurveyActivity model)
        {
            await surveyActivityRepository.InsertAsync(model);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<SurveyRecord>>> GetSurveyRecordList(long mallId, string SurveyMobile, string SurveyCardNo, long? SId, int? rewardType, int? rewardValue, int pageIndex = 0, int pageSize = 10)
        {
            var filter = SurveyRecordRepository.Filter.Where(e => e.MallID == mallId);
            if (!string.IsNullOrEmpty(SurveyMobile))
            {
                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.SurveyMobile == SurveyMobile));
            }
            if (!string.IsNullOrEmpty(SurveyCardNo))
            {
                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.SurveyCardNo == SurveyCardNo));
            }
            if (rewardType.HasValue)
            {
                switch (rewardType)
                {
                    case 1://积分
                        filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsRewardBonus == true));
                        break;
                    case 2://券
                        filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsRewardCoupon == true));
                        break;
                    case 3://游戏
                        filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsRewardGame == true));
                        break;
                    default:
                        break;
                }
            }
            if (rewardValue.HasValue)
            {
                switch (rewardValue)
                {
                    case 2://成功
                        filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsSendReward == true));
                        switch (rewardType)
                        {

                            case 1://积分
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsRewardBonusSuccess == true));
                                break;
                            case 2://券
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.RewardCouponStatus == RewardStatus.Success));
                                break;
                            case 3://游戏
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.RewardGameStatus == RewardStatus.Success));
                                break;
                            default:
                                break;
                        }
                        break;
                    case 3://部分成功
                        filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsSendReward == true));
                        switch (rewardType)
                        {
                            case 1://积分
                                break;
                            case 2://券
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.RewardCouponStatus == RewardStatus.PartialSuccess));
                                break;
                            case 3://游戏
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.RewardGameStatus == RewardStatus.PartialSuccess));
                                break;
                            default:
                                break;
                        }
                        break;
                    case -2://失败
                        filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsSendReward == true));
                        switch (rewardType)
                        {
                            case 1://积分
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsRewardBonusSuccess == false));
                                break;
                            case 2://券
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.RewardCouponStatus == RewardStatus.Fail));
                                break;
                            case 3://游戏
                                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.RewardGameStatus == RewardStatus.Fail));
                                break;
                            default:
                                break;
                        }
                        break;
                    case 10://已达上限
                        filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.IsSendReward == false));
                        break;
                    default:
                        break;
                }
            }
        
            if (SId.HasValue)
            {
                filter = SurveyRecordRepository.Filter.And(filter, SurveyRecordRepository.Filter.Where(e => e.ActivityID == SId));
            }
            if (pageIndex == 0)
            {
                var allList = await surveyRecordRepository.GetListAsync(filter, sort: SurveyRecordRepository.Sort.Descending(e => e.CreateTime));
                return new Tuple<long, List<SurveyRecord>>(0, allList);
            }
            var count = await surveyRecordRepository.CountAsync(filter);
            var list = await surveyRecordRepository.GetListAsync(filter, sort: SurveyRecordRepository.Sort.Descending(e => e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<SurveyRecord>>(count, list);
        }

        public static async Task<SurveyRecord> GetSurveyRecordByID(long mallId,long RID)
        {
            return await surveyRecordRepository.GetAsync(e => e.ID == RID&&e.MallID==mallId);
        }

        public static async Task findOneAndUpdateRecord(Expression<Func<SurveyRecord, bool>> filterExp, UpdateDefinition<SurveyRecord> update)
        {
            await surveyRecordRepository.FindOneAndUpdateAsync(filterExp, update);
        }

        public static async Task findOneAndUpdateActivity(Expression<Func<SurveyActivity, bool>> filterExp,UpdateDefinition<SurveyActivity> update)
        {
            await surveyActivityRepository.FindOneAndUpdateAsync(filterExp, update);
        }

        /// <summary>
        /// 获取组合列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<SurveyGroupActivity>>> GetSurveyGroupActivityList(long mallId, string name, int pageIndex = 1, int pageSize = 10) { 
            var filter = SurveyGroupActivityRepository.Filter.Where(e => e.MallID == mallId);
            if (!string.IsNullOrEmpty(name))
            {
                filter = SurveyGroupActivityRepository.Filter.And(filter, SurveyGroupActivityRepository.Filter.Where(e => e.Name.Contains(name)));
            }
            var count = await surveyGroupActivityRepository.CountAsync(filter);
            var list = await surveyGroupActivityRepository.GetListAsync(filter, sort: SurveyGroupActivityRepository.Sort.Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<SurveyGroupActivity>>(count, list);
        }
        /// <summary>
        /// 更新信息
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> updateSurveyGroupActivity(SurveyGroupActivity activity) 
        {
            if (activity.ID > 0)
            {
                var newActivity =await surveyGroupActivityRepository.FindOneAndUpdateAsync(Builders<SurveyGroupActivity>.Filter.Where(x => x.ID == activity.ID), Builders<SurveyGroupActivity>.Update.Set(x=>x.Name,activity.Name).Set(x=>x.ActivityIds,activity.ActivityIds));
                if (newActivity==null) {
                    return new Tuple<bool, string>(false, "操作失败");
                }
            }
            else 
            {
                await surveyGroupActivityRepository.InsertAsync(activity);
                if (activity.ID<=0) {
                    return new Tuple<bool, string>(false, "操作失败");
                }
            }
            return new Tuple<bool, string>(true, "操作成功");
        }
        /// <summary>
        /// 获取组合问卷详情
        /// </summary>
        /// <returns></returns>
        public static async Task<SurveyGroupActivity> GetSurveyGroupActivity(long MallId,long Id)
        {
            var groupActivty = await surveyGroupActivityRepository.GetAsync(x => x.MallID == MallId && x.ID == Id);
            if (groupActivty==null)
            {
                return null;
            }
            groupActivty.Activities = (await surveyActivityRepository.GetListAsync(
                Builders<SurveyActivity>.Filter.Where(x => x.MallID == MallId && x.Status == SurveyStatus.OnLine || (x.Status == SurveyStatus.OffLine && groupActivty.ActivityIds.Contains(x.ID))), Builders<SurveyActivity>.Projection.Include(x => x.ID).Include(x => x.SurveyName).Include(x => x.Status)
                )).Select(x => new ActivityInfo()
                {
                    Id = x.ID,
                    Name = x.SurveyName,
                    Status = x.Status

                }).ToList();
            return groupActivty;
        }

        /// <summary>
        /// 获取可选问卷
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<List<ActivityInfo>> GetSelectableActivityInfo(long mallId) 
        {
            return (await surveyActivityRepository.GetListAsync(
                 Builders<SurveyActivity>.Filter.Where(x => x.Status == SurveyStatus.OnLine&&x.MallID==mallId), Builders<SurveyActivity>.Projection.Include(x => x.ID).Include(x => x.SurveyName).Include(x => x.Status)
                 )).Select(x => new ActivityInfo()
                 {
                     Id = x.ID,
                     Name = x.SurveyName,
                     Status = x.Status

                 }).ToList();
        }
    }
}
