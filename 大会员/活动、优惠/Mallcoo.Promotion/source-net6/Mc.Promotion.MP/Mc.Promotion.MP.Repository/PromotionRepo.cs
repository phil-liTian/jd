using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Bson;
using MongoDB.Driver;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ActEntity = Mc.Promotion.ActivityEntity.Promotion;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 活动、优惠
    /// </summary>
    public class PromotionRepo: MallBase_OPLogRepo<ActEntity,long>
    {
        private ActivityLabelSummaryRepo activityLabelSummaryRepo => RepositoryContainer.Resolve<ActivityLabelSummaryRepo>();

        /// <summary>
        /// 获取活动
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<ActEntity> GetActivity(long id)
        {
            return GetAsync(t => t.ID == id && t.UsedForType == PromotionUsedForType.Activity);
        }

        /// <summary>
        /// 获取优惠
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<ActEntity> GetPromotion(long id)
        {
            return GetAsync(t => t.ID == id && t.UsedForType == PromotionUsedForType.Promotion);
        }

        #region 新增成功后修改数据
        /// <summary>
        /// 新增成功后修改数据
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="rewardPlans">配置的计划</param>
        /// <returns></returns>
        public async Task ModifyActivity(long id, List<RewardPlan> rewardPlans)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update//.Set(x => x.Status, Status.Normal) //多场次循环周期只有在冻结情况下操作，所以状态不予修改
                               .Set(x => x.RewardPlanList, rewardPlans);
            await base.UpdateOneAsync(filter, update);
        }

        #endregion

        #region 列表
        /// <summary>
        /// 活动列表页面分页查询
        /// </summary>
        /// <param name="usedForType">活动还是优惠</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="Status">状态</param>
        /// <param name="StartTime">活动开始时间</param>
        /// <param name="EndTime">活动结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<ActEntity>> GetList(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, int? SessionType, string keyword = "", string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(usedForType, mallID, status, startTime, endTime, name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType, keyword);

            SortDefinition<ActEntity> sort = null;
            switch (sf)
            {
                case "_id":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.ID) : PromotionRepo.Sort.Ascending(t => t.ID);
                    break;
                case "Name":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.Name) : PromotionRepo.Sort.Ascending(t => t.Name);
                    break;
                case "StartTime":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.StartTime) : PromotionRepo.Sort.Ascending(t => t.StartTime);
                    break;
                case "PublishStartTime":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.PublishStartTime) : PromotionRepo.Sort.Ascending(t => t.PublishStartTime);
                    break;
                case "Rank":
                    sort = sd == "desc" ? Sort.Descending(t => t.Rank) : Sort.Ascending(t => t.Rank);
                    break;
                default:
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.ID) : PromotionRepo.Sort.Ascending(t => t.ID);
                    break;
            }


            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }
        #endregion

        /// <summary>
        /// 活动是否存在
        /// </summary>
        /// <param name="usedForType"></param>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="name"></param>
        /// <param name="ID"></param>
        /// <param name="CategoryID"></param>
        /// <param name="SubCategoryID"></param>
        /// <param name="NotShowInList"></param>
        /// <param name="Plane"></param>
        /// <param name="SessionType"></param>
        /// <param name="keyword"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, int? SessionType, string keyword = "", string sf = "_id", string sd = "desc")
        {
            var filter = GetListFilter(usedForType, mallID, status, startTime, endTime, name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType, keyword);
            return await ExistsAsync(filter: filter);
        }

        public async Task<long> ActivityCount(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, int? SessionType, string keyword = "", string sf = "_id", string sd = "desc")
        {
            var filter = GetListFilter(usedForType, mallID, status, startTime, endTime, name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType, keyword);
            return await CountAsync(filter: filter);
        }


        #region 数量
        /// <summary>
        /// 活动数量
        /// </summary>
        /// <param name="usedForType">活动还是优惠</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="Status">状态</param>
        /// <param name="StartTime">活动开始时间</param>
        /// <param name="EndTime">活动结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <returns></returns>
        public Task<long> GetCount(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, int? SessionType, string keyword = "")
        {
            var filter = GetListFilter(usedForType, mallID, status, startTime, endTime, name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, SessionType, keyword);
            return CountAsync(filter);
        }
        /// <summary>
        /// 活动数量
        /// </summary>
        /// <param name="usedForType">活动还是优惠</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="Status">状态</param>
        /// <param name="StartTime">活动开始时间</param>
        /// <param name="EndTime">活动结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <returns></returns>
        public Task<long> GetCount(PromotionUsedForType usedForType, long mallID, Status? status, string keyword = "")
        {
            return GetCount(usedForType, mallID, status, null, null, "", null, null, null, null, null, null, keyword);
        }
        #endregion

        /// <summary>
        /// 获取优惠
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<List<ActEntity>> GetPromotionListByCategory(PromotionUsedForType usedForType, long categoryID, long parentCategoryID)
        {
            List<FilterDefinition<ActEntity>> filterList = new List<FilterDefinition<ActEntity>>();
            filterList.Add(Filter.Eq(x => x.UsedForType, usedForType));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            if (parentCategoryID == 0)
            {//一级分类
                filterList.Add(Filter.Eq(x => x.CategoryID, categoryID));
            }
            else
            {//二级分类
                filterList.Add(Filter.Eq(x => x.SubCategoryID, categoryID));
            }
            var filter = Filter.And(filterList);
            return GetListAsync(filter);
        }


        #region 查询主表数据
        public async Task<ActEntity> GetByID(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            return await base.GetAsync(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 修改资格核心ID
        public async Task SetCommpageID(long promotionID, string commpageID)
        {
            var filter = Filter.Eq(x => x.ID, promotionID);
            var update = Update.Set(x => x.CommpageID, commpageID);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        // [BzLogAdviceAsync(BzType = 4, ConnName = "MongoDB_SP_Mall", DBName = "SP_Mall", EntityName = "Mc.Mall.Entity.Promotion")]
        public async Task<UpdateResult> UpdateAsync(long id, ActEntity model)
        {
            return await UpdateEntityAsync(t => t.ID == id, model);
        }

        protected override async Task<UpdateResult> UpdateEntityAsync(Expression<Func<ActEntity, bool>> filter,
            ActEntity entity, WriteConcern writeConcern = null)
        {
            if (entity.UsedForType != PromotionUsedForType.Activity)
            {
                return await base.UpdateEntityAsync(filter, entity, writeConcern);
            }

            var writesLabels = entity.UserIdentityList?.Any(x => !string.IsNullOrWhiteSpace(x)) == true;
            var update = await CreateUpdateDefinitionAsync(entity);
            var collection = GetCollection((MongoCollectionSettings)null);
            var activityFilter = Filter.Where(filter) & Filter.Eq(x => x.ID, entity.ID) &
                                 Filter.Eq(x => x.MallID, entity.MallID) & Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity);
            return await activityLabelSummaryRepo.UpdateActivityAsync(collection, entity.ID, activityFilter, writesLabels,
                (session, condition, token) => session == null
                    ? base.UpdateOneAsync(condition, update, writeConcern: writeConcern ?? WriteConcern.Acknowledged)
                    : collection.UpdateOneAsync(session, condition, update, cancellationToken: token),
                result => result.MatchedCount > 0);
        }

        private async Task<bool> UpdateActivityStatusAsync(long id, FilterDefinition<ActEntity> filter, UpdateDefinition<ActEntity> update)
        {
            var collection = GetCollection((MongoCollectionSettings)null);
            var result = await activityLabelSummaryRepo.UpdateActivityAsync(collection, id, filter, false,
                (session, condition, token) => session == null
                    ? base.FindOneAndUpdateAsync(condition, update)
                    : collection.FindOneAndUpdateAsync(session, condition, update, cancellationToken: token),
                activity => activity != null);
            return result != null;
        }

        #region 修改活动优惠券关联数据
        /// <summary>
        /// 修改活动优惠券关联数据
        /// </summary>
        /// <param name="actEn"></param>
        /// <returns></returns>
        public async Task ModifyCouponScope(ActEntity actEn)
        {
            var filter = Filter.Eq(x => x.ID, actEn.ID);
            var update = Update.Set(x => x.CouponRuleIdList, actEn.CouponRuleIdList)
                               .Set(x => x.ScopeType, actEn.ScopeType)
                               .Set(x => x.PromotionCoupons, actEn.PromotionCoupons)
                               .Set(x => x.ShopIDList, actEn.ShopIDList)
                ;
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 查询条件拼接
        FilterDefinition<ActEntity> GetListFilter(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, int? SessionType, string keyword = "")
        {
            List<FilterDefinition<ActEntity>> filterList = new List<FilterDefinition<ActEntity>>();
            filterList.Add(Filter.Eq(x => x.UsedForType, usedForType));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (usedForType == PromotionUsedForType.Activity)
            {
                filterList.Add(Filter.Ne(x => x.IsMerchantCreation, true));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.StartTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.EndTime, endTime.Value));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.ToLower().Contains(name.ToLower())));
            }
            if (ID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, ID.Value));
            }
            if (CategoryID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CategoryID, CategoryID.Value));
            }
            if (SubCategoryID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.SubCategoryID, SubCategoryID.Value));
            }
            if (NotShowInList.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.NotShowInList, NotShowInList.Value));
            }
            if (Plane.HasValue)
            {
                if (Plane.Value == 0)//即将开始
                {
                    filterList.Add(Filter.Gt(x => x.StartTime, DateTime.Now));
                }
                else if (Plane.Value == 2)//已结束
                {
                    filterList.Add(Filter.Lt(x => x.EndTime, DateTime.Now));
                }
                else if (Plane.Value == 1)//进行中
                {
                    filterList.Add(Filter.Lte(x => x.StartTime, DateTime.Now));
                    filterList.Add(Filter.Gt(x => x.EndTime, DateTime.Now));
                }
            }
            if (SessionType.HasValue)
            {
                if (SessionType.Value == (int)PromotionSessionType.Single)//单场次
                {
                    filterList.Add(Filter.Where(x => x.SessionType == PromotionSessionType.Single));
                }
                else if (SessionType.Value == (int)PromotionSessionType.Multi)//多场次
                {
                    filterList.Add(Filter.Where(x => x.SessionType == PromotionSessionType.Multi));
                }
                else if (SessionType.Value == (int)PromotionSessionType.Cycle)//周期场次(结合是否需要报名来判定)
                {
                    filterList.Add(Filter.Where(x => x.SessionType == PromotionSessionType.Cycle));
                }
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                long keyID = 0;
                if (long.TryParse(keyword, out keyID))
                {
                    filterList.Add(Filter.Or(Filter.Where(x => x.Name.ToLower().Contains(keyword.ToLower())), Filter.Eq(x => x.ID, keyID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => x.Name.ToLower().Contains(keyword.ToLower())));
                }
            }

            var filter = Filter.And(filterList);
            return filter;
        }
        #endregion

        #region 查询商户审核活动列表
        public async Task<Tuple<List<ActEntity>, long>> GetMerchantList(long mallID, long? categoryID, long? subCategoryID, string shopName, DateTime? startTime,
            DateTime? endTime, string name, long actID, int examineStatus, int actType, int sessionType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetActFilter(mallID, categoryID, subCategoryID, shopName, startTime, endTime, name, actID, examineStatus, actType, sessionType);
            var count = await base.CountAsync(filter);
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(x => x.CreateTime);
            var list = await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);
            return new Tuple<List<ActEntity>, long>(list, count);
        }
        #endregion

        #region 商户活动审核
        /// <summary>
        /// 商户活动审核
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="auditStatus">审核状态【1、审核通过；2、审核驳回】</param>
        /// <param name="remark">描述</param>
        /// <returns></returns>
        public async Task<bool> ChangeMerchantReviewStatus(long actID, int auditStatus, string remark = "")
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, actID),
                                Filter.Eq(x => x.MerchantReviewStatus, MerchantReviewStatus.UnAudited)
                );
            var update = Update.Set(x => x.RejectRemark, remark);
            if (auditStatus == 1)
            {
                update = update.Set(x => x.MerchantReviewStatus, MerchantReviewStatus.OnLine)
                               .Set(x => x.Status, Status.Normal);
            }
            else
            {
                update = update.Set(x => x.MerchantReviewStatus, MerchantReviewStatus.AuditReject)
                                 .Set(x => x.Status, Status.Freezed);
            }
            return await UpdateActivityStatusAsync(actID, filter, update);
        }
        #endregion

        #region 修改驳回理由
        /// <summary>
        /// 修改驳回理由
        /// </summary>
        /// <param name="actID"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task<bool> ChangeMerchantRemark(long actID, string remark = "")
        {
            var actEn = await base.GetAsync(actID);
            if (actEn == null || actEn.ID < 1)
            {
                return false;
            }
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, actID),
                                Filter.Eq(x => x.MerchantReviewStatus, MerchantReviewStatus.AuditReject)
                );
            var historyRemark = string.IsNullOrEmpty(actEn.RejectRemark) ? "" : (actEn.RejectRemark + (string.IsNullOrEmpty(actEn.RejectRemarkHistory) ? "" : ("," + actEn.RejectRemarkHistory)));
            var update = Update.Set(x => x.RejectRemark, remark).Set(x => x.RejectRemarkHistory, historyRemark);
            var findEn = await base.FindOneAndUpdateAsync(filter, update);
            return findEn != null;
        }
        #endregion

        #region 获取查询条件

        private FilterDefinition<ActEntity> GetActFilter(long mallID, long? categoryID, long? subCategoryID, string shopName, DateTime? startTime,
            DateTime? endTime, string name, long actID, int examineStatus, int actType, int sessionType)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallID, mallID),
                               Filter.Gt(x => x.ShopID, 0),
                               Filter.Ne(x => x.MerchantReviewStatus, MerchantReviewStatus.Staging)
               );
            #region 参数判断
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID, categoryID.Value)
                    );
            }
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID, subCategoryID.Value)
                    );
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.ShopName.Contains(shopName))
                    );
            }
            if (startTime.HasValue && endTime.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.StartTime, startTime.Value),
                                Filter.Lte(x => x.EndTime, endTime.Value)
                    );
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.Name.Contains(name))
                    );
            }
            if (actID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ID, actID)
                    );
            }
            if (examineStatus > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.MerchantReviewStatus, (MerchantReviewStatus)examineStatus)
                    );
            }
            if (actType > 0)
            {
                if (actType == 1)//即将开始
                {
                    filter = Filter.And(
                               filter,
                               Filter.Gt(x => x.StartTime, DateTime.Now)
                   );
                }
                else if (actType == 2)//进行中
                {
                    filter = Filter.And(
                              filter,
                              Filter.Lt(x => x.StartTime, DateTime.Now),
                              Filter.Gt(x => x.EndTime, DateTime.Now)
                     );
                }
                else if (actType == 3)//已结束
                {
                    filter = Filter.And(
                              filter,
                              Filter.Lt(x => x.EndTime, DateTime.Now)
                     );
                }
            }
            if (sessionType > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SessionType, (PromotionSessionType)sessionType)
                    );
            }
            #endregion

            return filter;
        }

        #endregion

        #region 如果新增投放时，投放出现问题 则把活动中券数据删除 且把状态置为冻结

        /// <summary>
        /// 把当前条的数据状态更改为冻结
        /// </summary>
        /// <param name="id">活动ID</param>
        /// <returns></returns>
        public async Task ModifyActivitySomeStatus(long id)
        {
            var filter = Filter.Eq(x=>x.ID, id);
            var update = Update.Set(x => x.RewardPlanList, new List<RewardPlan>()).Set(x=>x.Status, Status.Freezed);
            await UpdateActivityStatusAsync(id, filter, update);
        }

        #endregion

        #region 获取有效的周期数据
        /// <summary>
        /// 获取有效的周期数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<ActEntity>> GetNormalCycleSessionActivityList()
        {
            var filter = Filter.And(
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Eq(x => x.IsNeedSign, true),
                                Filter.Eq(x => x.IsMultiSession, true),
                                Filter.Eq(x => x.MultiSessionType, 1),
                                Filter.Eq(x => x.SessionType, PromotionSessionType.Multi),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion
    }
}
