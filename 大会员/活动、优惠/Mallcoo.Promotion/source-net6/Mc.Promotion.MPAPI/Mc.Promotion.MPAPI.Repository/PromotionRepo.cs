using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SPEntity = Mc.Mall.Entity;

namespace Mc.Promotion.MPAPI.Repository
{
    /// <summary>
    /// 活动优惠主表
    /// </summary>
    public class PromotionRepo : MallSPBaseRepository_Mongo<SPEntity.Promotion, long>
    {
        #region 查询商家活动列表
        /// <summary>
        /// 查询活动列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="promotionUsedForType">类型</param>
        /// <returns></returns>
        public async Task<Tuple<List<SPEntity.Promotion>,long>> GetActivityList(GetActivityListRequest request, PromotionUsedForType promotionUsedForType)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,request.MallID),
                                Filter.Eq(x => x.UsedForType, promotionUsedForType),
                                Filter.Eq(x => x.ShopID,request.ShopID),
                                Filter.Ne(x => x.Status, Status.Deleted)
                                //Filter.Eq(x => x.Status, Mall.Enum.Status.Normal)
                );
            if (request.PromotionSessionType.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SessionType,request.PromotionSessionType)
                    );
            }
            if (!string.IsNullOrEmpty(request.Keyword))
            {
                filter = Filter.And(
                               filter,
                               Filter.Where(x => x.Name.Contains(request.Keyword))
                   );
            }
            if(request.CategoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID,request.CategoryID)
                    );
            }
            if(request.SubCategoryID > 0)
            {
                filter = Filter.And(
                               filter,
                               Filter.Eq(x => x.SubCategoryID, request.SubCategoryID)
                   );
            }
            if (request.MerchantReviewStatus.HasValue && request.MerchantReviewStatus.Value > 0)
            {
                filter = Filter.And(
                              filter,
                              Filter.Eq(x => x.MerchantReviewStatus, request.MerchantReviewStatus.Value)
                  );
            }
            var totalCount = await base.CountAsync(filter: filter);
            var sort = Sort.Descending(x => x.CreateTime);
            if (request.PageID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Lt(x => x.ID, request.PageID)
                    );
                var list = await base.GetListAsync(filter: filter, sort: sort, limit: request.PageSize);
                return new Tuple<List<SPEntity.Promotion>, long>(list, totalCount);
            }
            else
            {
                var skip = (request.PageIndex - 1) * request.PageSize;
                var list = await base.GetListAsync(filter: filter, sort: sort, limit: request.PageSize, skip: skip);
                return new Tuple<List<SPEntity.Promotion>, long>(list, totalCount);
            }
        }
        #endregion

        #region 修改基础信息
        /// <summary>
        /// 修改基础信息
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<SPEntity.Promotion> ModifyActivityInfo(SPEntity.Promotion activityModel)
        {
            var filter = Filter.Eq(x => x.ID, activityModel.ID);
            var update = Update.Set(x => x.Name, activityModel.Name)
                               .Set(x => x.CategoryID, activityModel.CategoryID)
                               .Set(x => x.CategoryName, activityModel.CategoryName)
                               .Set(x => x.SubCategoryID, activityModel.SubCategoryID)
                               .Set(x => x.SubCategoryName, activityModel.SubCategoryName)
                               .Set(x => x.StartTime, activityModel.StartTime)
                               .Set(x => x.EndTime, activityModel.EndTime)
                               .Set(x => x.ShowStartTime, activityModel.ShowStartTime)
                               .Set(x => x.ShowEndTime, activityModel.ShowEndTime)
                               .Set(x => x.Rank, activityModel.Rank)
                               .Set(x => x.Photo, activityModel.Photo)
                               .Set(x => x.Article, activityModel.Article)
                               .Set(x => x.Pact, activityModel.Pact)
                               .Set(x => x.IsSupportShare, activityModel.IsSupportShare)
                               .Set(x => x.AppletRelay, activityModel.AppletRelay)
                               .Set(x => x.IsNeedSign, activityModel.IsNeedSign)
                               .Set(x => x.SignStartTime,activityModel.SignStartTime)
                               .Set(x => x.SignEndTime,activityModel.SignEndTime)
                               .Set(x => x.SessionType, activityModel.SessionType)
                               .Set(x => x.IsMultiSession,activityModel.SessionType == PromotionSessionType.Multi)
                               .Set(x => x.IsSignLimit, activityModel.IsSignLimit)
                               .Set(x => x.SignLimitCount, activityModel.SignLimitCount)
                               .Set(x => x.SingleSignCount, activityModel.SingleSignCount)
                                .Set(x => x.IsNeedCardType, activityModel.IsNeedCardType)
                                 .Set(x => x.IsAllCardType, activityModel.IsAllCardType)
                                 .Set(x => x.MallCardTypeIDList, activityModel.MallCardTypeIDList ?? new List<long>())
                                 .Set(x => x.MallCardTypeName,activityModel.MallCardTypeName ?? string.Empty)
                                 .Set(x => x.IsIncludeVipCard, activityModel.IsIncludeVipCard)
                                 .Set(x => x.VipCardTypeIDList, activityModel.VipCardTypeIDList ?? new List<long>())
                                 .Set(x => x.VipCardTypeName, activityModel.VipCardTypeName ?? string.Empty)
                                 .Set(x => x.IsNeedFee,activityModel.IsNeedFee)
                               .Set(x => x.PayType,activityModel.PayType)
                               .Set(x => x.TotalAmount,activityModel.TotalAmount)
                               .Set(x => x.PayAmount,activityModel.PayAmount)
                               .Set(x => x.IsDeductionBonus,activityModel.IsDeductionBonus)
                               .Set(x => x.DeductionBonus,activityModel.DeductionBonus)
                               .Set(x => x.IsSupportRefund,activityModel.IsSupportRefund)
                               .Set(x => x.RefundDateType,activityModel.RefundDateType)
                               .Set(x => x.IsRefundAudit, activityModel.IsRefundAudit)
                               .Set(x => x.MerchantReviewStatus,activityModel.MerchantReviewStatus)
                               .Set(x => x.Status, Status.Freezed)
                               .Set(x => x.CouponRuleID,activityModel.CouponRuleID)
                               ;
            return await UpdateActivityAndLabelsAsync(activityModel.ID, filter, update);
        }
        #endregion


        #region 上线活动
        /// <summary>
        /// 上线活动
        /// </summary>
        /// <param name="reqeust"></param>
        /// <returns></returns>
        public async Task<bool> OnLineActivity(MerchantStatusRequest reqeust, MerchantReviewStatus status)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID,reqeust.ActID),
                                Filter.Eq(x => x.MallID,reqeust.MallID),
                                Filter.Eq(x => x.ShopID,reqeust.ShopID)
                );
            var update = Update.Set(x => x.MerchantReviewStatus, status);
            if(status == MerchantReviewStatus.OnLine)
            {
                update = update.Set(x => x.Status, Status.Normal);
            }
            var updateEn = await UpdateActivityAndLabelsAsync(reqeust.ActID, filter, update);
            return updateEn != null;
        }
        #endregion

        #region 下线活动
        /// <summary>
        /// 活动下线
        /// </summary>
        /// <param name="reqeust"></param>
        /// <returns></returns>
        public async Task<bool> OffLineActivity(MerchantStatusRequest reqeust)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, reqeust.ActID),
                                Filter.Eq(x => x.MallID, reqeust.MallID),
                                Filter.Eq(x => x.ShopID, reqeust.ShopID)
                );
            var update = Update.Set(x => x.MerchantReviewStatus, MerchantReviewStatus.OffLine).Set(x => x.Status, Status.Freezed);
            var updateEn = await UpdateActivityAndLabelsAsync(reqeust.ActID, filter, update);
            return updateEn != null;
        }
        #endregion

        #region 状态变为正常
        /// <summary>
        /// 状态变为正常
        /// </summary>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task ModifyStatus(long actID)
        {
            var filter = Filter.Eq(x => x.ID, actID);
            var update = Update.Set(x => x.Status, Status.Normal);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改奖励计划数据
        /// <summary>
        /// 修改奖励计划数据
        /// </summary>
        /// <param name="actID"></param>
        /// <param name="rewardPlanList"></param>
        /// <returns></returns>
        public async Task ModifyRewardPlan(long actID,List<RewardPlan> rewardPlanList)
        {
            var filter = Filter.Eq(x => x.ID, actID);
            var update = Update.Set(x => x.RewardPlanList, rewardPlanList);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 删除数据
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<bool> DelAct(long actID,long userID,string userName)
        {
            var filter = Filter.Eq(x => x.ID,actID);
            var update = Update.Set(x => x.Status, Status.Deleted)
                               .Set(x => x.UpdateTime,DateTime.Now)
                               .Set(x => x.Updator, userName)
                               .Set(x => x.UpdatorID,userID);
            var upEn = await UpdateActivityAndLabelsAsync(actID, filter, update);
            return upEn != null;
        }

        private Task<SPEntity.Promotion> UpdateActivityAndLabelsAsync(long activityId,
            FilterDefinition<SPEntity.Promotion> filter, UpdateDefinition<SPEntity.Promotion> update)
        {
            var collection = GetCollection((MongoCollectionSettings)null);
            var summaries = collection.Database.GetCollection<BsonDocument>(ActivityLabelSummaryUpdater.SummaryCollectionName);
            return ActivityLabelSummaryUpdater.UpdateActivityAsync(collection, summaries, activityId, filter, false,
                (session, condition, token) => session == null
                    ? base.FindOneAndUpdateAsync(filter: condition, update: update)
                    : collection.FindOneAndUpdateAsync(session, condition, update,
                        new FindOneAndUpdateOptions<SPEntity.Promotion> { ReturnDocument = ReturnDocument.After }, token),
                activity => activity != null);
        }
        #endregion

        #region 定制组件查询
        /// <summary>
        /// 查询列表数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tuple<List<SPEntity.Promotion>,long>> GetActList(GetActListRequest request)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, request.MallID),
                                Filter.Eq(x=> x.UsedForType, PromotionUsedForType.Activity)
                );
            if (request.CategoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID, request.CategoryID)
                    );
            }
            if (request.SubCategoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID, request.CategoryID)
                    );
            }
            if (request.IsShowInline.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.NotShowInList,!request.IsShowInline.Value)
                    );
            }
            if (!string.IsNullOrEmpty(request.StartTime))
            {
                var dateTime = DateTime.Now;
                DateTime.TryParse(request.StartTime, out dateTime);
                filter = Filter.And(
                               filter,
                               Filter.Gte(x => x.StartTime, dateTime.Date)
                   );
            }
            if (!string.IsNullOrEmpty(request.EndTime))
            {
                var dateTime = DateTime.Now;
                DateTime.TryParse(request.EndTime, out dateTime);
                filter = Filter.And(
                               filter,
                               Filter.Lte(x => x.EndTime, dateTime.Date.AddDays(1).AddSeconds(-1))
                );
            }
            if(request.ActID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ID,request.ActID)
                    );
            }
            if(!string.IsNullOrEmpty(request.Name))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.Name.ToLower().Contains(request.Name.ToLower()) || (!string.IsNullOrEmpty(x.SubTitle) && x.SubTitle.ToLower().Contains(request.Name.ToLower())))
                    ) ;
            }
            switch (request.Status)
            {
                case 1:
                    filter = Filter.And(
                                    filter,
                                   Filter.Eq(x => x.Status, Status.Normal)
                        );
                    break;
                case 2:
                    filter = Filter.And(
                                    filter,
                                   Filter.Eq(x => x.Status, Status.Freezed)
                        );
                    break;
                default:
                    filter = Filter.And(
                                    filter,
                                    Filter.Or(
                                           Filter.Eq(x => x.Status, Status.Normal),
                                           Filter.Eq(x => x.Status, Status.Freezed)
                                        )
                        );
                    break;
            }
            if (request.SessionType > 0)
            {
                switch(request.SessionType)
                {
                    case 1:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.SessionType , PromotionSessionType.Single)
                            );
                        break;
                    case 2:
                        filter = Filter.And(
                                       filter,
                                       Filter.Eq(x => x.SessionType, PromotionSessionType.Multi)
                           );
                        break;
                    case 3:
                        filter = Filter.And(
                                       filter,
                                       Filter.Eq(x => x.SessionType, PromotionSessionType.Cycle)
                           );
                        break;
                }
            }

            var count = await base.CountAsync(filter);
            if(count > 0)
            {
                var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
                return new Tuple<List<SPEntity.Promotion>, long>(list,count);
            }
            return new Tuple<List<SPEntity.Promotion>, long>(new List<SPEntity.Promotion>(), 0);
        }

        #endregion
    }
}
