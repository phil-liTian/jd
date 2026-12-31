using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMEntity = Mc.Mall.Entity;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 活动优惠仓储
    /// </summary>
    public class PromotionRepo : MallSPBaseRepository_Mongo<MMEntity.Promotion, long>
    {
        #region 通过Id查询返回需要的数据
        public async Task<Mall.Entity.Promotion> GetActiviy(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var projection = Projection.Include(x => x.Name)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.SignStartTime);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        public async Task<List<MMEntity.Promotion>> GetPromotions(List<long> ids, PromotionUsedForType promotionUsedForType)
        {
            var filter = Filter.And(
                                Filter.In(x => x.ID,ids),
                                Filter.Eq(x => x.UsedForType, promotionUsedForType),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.NotShowInList,false),
                                Filter.Gte(x => x.EndTime , DateTime.Now),
                                Filter.Lte(x => x.StartTime , DateTime.Now)
                );

            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);

            return await GetListAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 查询活动
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MMEntity.Promotion GetByID(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity)
                );
            var projection = Projection.Include(x => x.Name)
                                       .Include(x => x.MallID)
                                       .Include(x => x.IsAutoExpiredRefund);
            return base.Get(filter: filter, projection: projection);
        }

        #region 修改活动优惠券关联数据
        /// <summary>
        /// 修改活动优惠券关联数据
        /// </summary>
        /// <param name="actEn"></param>
        /// <returns></returns>
        public async Task ModifyCouponScope(MMEntity.Promotion actEn)
        {
            var filter = Filter.Eq(x => x.ID, actEn.ID);
            var update = Update.Set(x => x.CouponRuleIdList, actEn.CouponRuleIdList)
                               .Set(x => x.ScopeType, actEn.ScopeType)
                               .Set(x => x.PromotionCoupons, actEn.PromotionCoupons)
                               .Set(x => x.ShopIDList, actEn.ShopIDList)
                ;
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 修改活动优惠券关联数据【同步】
        /// </summary>
        /// <param name="actEn"></param>
        public void ModifyCouponScopeSync(MMEntity.Promotion actEn)
        {
            var filter = Filter.Eq(x => x.ID, actEn.ID);
            var update = Update.Set(x => x.CouponRuleIdList, actEn.CouponRuleIdList)
                               .Set(x => x.ScopeType, actEn.ScopeType)
                               .Set(x => x.PromotionCoupons, actEn.PromotionCoupons)
                               .Set(x => x.ShopIDList, actEn.ShopIDList)
                ;
            base.UpdateOne(filter: filter, update: update);
        }
        #endregion

        #region 查询活动
        /// <summary>
        /// 查询商场使用适用范围的列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="usedForType">用途【活动、优惠】</param>
        /// <param name="couponRuleID">券规则ID</param>
        /// <returns></returns>
        public  List<MMEntity.Promotion> GetListByCouponRule(long mallID, PromotionUsedForType usedForType, long couponRuleID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, usedForType),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Where(x => x.CouponRuleIdList != null && x.CouponRuleIdList.Contains(couponRuleID)),
                                Filter.Or(
                                       Filter.Eq(x => x.Status, Status.Freezed),
                                       Filter.Eq(x => x.Status, Status.Normal)
                                    )
                );
            return base.GetList(filter: filter);
        }
        #endregion

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public Task<Mall.Entity.Promotion> GetPromotionByID(long id, long mallId)
        {
            var filter = Filter.Eq(x => x.ID, id) & Filter.Eq(x => x.MallID, mallId);
            return base.GetAsync(filter: filter);
        }

        #endregion

        #region 根据条件查询活动列表

        public async Task<List<Mall.Entity.Promotion>> GetActivityList(PromotionUsedForType usedForType, long mallID, int status, DateTime? startTime, DateTime? endTime, 
            string name, long actId, long categoryID, long subCategoryID, bool? notShowInList, int  plane, int sessionType,string sortField,string sortType,
            int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(usedForType,mallID,status,startTime,endTime,name,actId,categoryID,subCategoryID,notShowInList,plane,sessionType,sortField,sortType);
            var sort = Sort.Descending(x => x.ID);
            switch (sortField)
            {
                case "_id":
                    sort = sortType == "desc" ? PromotionRepo.Sort.Descending(t => t.ID) : PromotionRepo.Sort.Ascending(t => t.ID);
                    break;
                case "Name":
                    sort = sortType == "desc" ? PromotionRepo.Sort.Descending(t => t.Name) : PromotionRepo.Sort.Ascending(t => t.Name);
                    break;
                case "StartTime":
                    sort = sortType == "desc" ? PromotionRepo.Sort.Descending(t => t.StartTime) : PromotionRepo.Sort.Ascending(t => t.StartTime);
                    break;
                case "PublishStartTime":
                    sort = sortType == "desc" ? PromotionRepo.Sort.Descending(t => t.PublishStartTime) : PromotionRepo.Sort.Ascending(t => t.PublishStartTime);
                    break;
                case "Rank":
                    sort = sortType == "desc" ? Sort.Descending(t => t.Rank) : Sort.Ascending(t => t.Rank);
                    break;
                default:
                    sort = sortType == "desc" ? PromotionRepo.Sort.Descending(t => t.ID) : PromotionRepo.Sort.Ascending(t => t.ID);
                    break;
            }

            return await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        public async Task<long> GetActivityListCount(PromotionUsedForType usedForType, long mallID, int status, DateTime? startTime, DateTime? endTime,
            string name, long actId, long categoryID, long subCategoryID, bool? notShowInList, int plane, int sessionType, string sortField, string sortType)
        {
            var filter = GetListFilter(usedForType, mallID, status, startTime, endTime, name, actId, categoryID, subCategoryID, notShowInList, plane, sessionType, sortField, sortType);
            return await base.CountAsync(filter);
        }

            private FilterDefinition<Mall.Entity.Promotion> GetListFilter(PromotionUsedForType usedForType, long mallID, int status, DateTime? startTime, DateTime? endTime,
            string name, long actId, long categoryID, long subCategoryID, bool? notShowInList, int plane, int sessionType, string sortField, string sortType)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UsedForType, usedForType),
                                Filter.Eq(x => x.MallID, mallID)
                );
            if (categoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID, categoryID)
                    );
            }
            if (subCategoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID, subCategoryID)
                    );
            }
            if (notShowInList.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.NotShowInList, notShowInList.Value)
                    );
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.StartTime, startTime.Value)
                    );
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Lte(x => x.EndTime, endTime.Value)
                    );
            }
            if (actId > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ID, actId)
                    );
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.Name.ToLower().Contains(name.ToLower()))
                    );
            }
            if (status > -1)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.Status, status == 1 ? Status.Normal : Status.Freezed)
                    );
            }
            if (plane > -1)
            {
                if (plane == 0)
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Gt(x => x.StartTime, DateTime.Now)
                        );
                }
                else if (plane == 2)
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Lt(x => x.EndTime, DateTime.Now)
                        );
                }
                else if (plane == 1)
                {
                    filter = Filter.And(
                                   filter,
                                    Filter.Lte(x => x.StartTime, DateTime.Now),
                                   Filter.Gt(x => x.EndTime, DateTime.Now)
                       );
                }
            }
            if (sessionType > 0)
            {
                if (sessionType == 1)
                {
                    filter = Filter.And(
                                   filter,
                                   Filter.Eq(x => x.SessionType, PromotionSessionType.Single)
                       );
                }
                else if (sessionType == 2)
                {
                    filter = Filter.And(
                                  filter,
                                  Filter.Eq(x => x.SessionType, PromotionSessionType.Multi)
                      );
                }
                else if (sessionType == 3)
                {
                    filter = Filter.And(
                                  filter,
                                  Filter.Eq(x => x.SessionType, PromotionSessionType.Cycle)
                      );
                }
            }
            return filter;
        }

        #endregion
    }
}
