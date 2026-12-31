using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.Repository
{
    public class PromotionSignRepo : MallSPBaseRepository_Mongo<PromotionSign, long>
    {

        /// <summary>
        /// 活动报名列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="StartTime">活动报名开始时间</param>
        /// <param name="EndTime">活动报名结束时间</param>
        /// <param name="promotionName">活动名称</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetList(long mallID, DateTime? startTime, DateTime? endTime, string promotionName, long? promotionID, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, startTime, endTime, promotionName, promotionID);

            SortDefinition<PromotionSign> sort = null;
            switch (sf)
            {
                case "_id":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.ID) : PromotionSignRepo.Sort.Ascending(t => t.ID);
                    break;
                case "SignTime":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.SignTime) : PromotionSignRepo.Sort.Ascending(t => t.SignTime);
                    break;
                case "CardNo":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.CardNo) : PromotionSignRepo.Sort.Ascending(t => t.CardNo);
                    break;
                case "Mobile":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.Mobile) : PromotionSignRepo.Sort.Ascending(t => t.Mobile);
                    break;
                case "PromotionID":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.PromotionID) : PromotionSignRepo.Sort.Ascending(t => t.PromotionID);
                    break;
                case "PromotionName":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.PromotionName) : PromotionSignRepo.Sort.Ascending(t => t.PromotionName);
                    break;
                default:
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.ID) : PromotionSignRepo.Sort.Ascending(t => t.ID);
                    break;
            }


            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            var list = await GetListAsync(filter, sort: sort, limit: limit, skip: skip);
            return list;
        }


        FilterDefinition<PromotionSign> GetListFilter(long mallID, DateTime? startTime, DateTime? endTime, string promotionName, long? promotionID)
        {
            List<FilterDefinition<PromotionSign>> filterList = new List<FilterDefinition<PromotionSign>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.SignTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.SignTime, endTime.Value));
            }
            if (!string.IsNullOrEmpty(promotionName))
            {
                filterList.Add(Filter.Where(x => x.PromotionName.Contains(promotionName)));
            }
            if (promotionID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PromotionID, promotionID.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 活动报名数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="StartTime">活动报名开始时间</param>
        /// <param name="EndTime">活动报名结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, DateTime? startTime, DateTime? endTime, string promotionName, long? promotionID)
        {
            var filter = GetListFilter(mallID, startTime, endTime, promotionName, promotionID);
            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 活动入场核销
        /// </summary>
        public async Task<bool> ConsumeActivity(long mallID, long activityID, long userID, long consumeOperatorID, string consumeOperator, DateTime consumeTime)
        {
            var result = await UpdateOneAsync(t => t.MallID == mallID && t.UID==userID && t.PromotionID==activityID, Update.Set(x => x.IsConsumed, true).Set(x => x.ConsumeTime, consumeTime).Set(x => x.ConsumeOperatorID, consumeOperatorID).Set(x => x.ConsumeOperator, consumeOperator), writeConcern:WriteConcern.Acknowledged );
            return result.ModifiedCount > 0;
        }

        #region 更改报名状态
        /// <summary>
        /// 更改报名状态
        /// </summary>
        /// <param name="id">报名表ID</param>
        /// <param name="status">更改状态</param>
        /// <returns></returns>
        public async Task<PromotionSign> ModifySignStatus(long id, Status status,long couponID=0)
        {
            var filter = Filter.Eq(nameof(PromotionSign.ID), id);
            var update = Update.Set(nameof(PromotionSign.Status), status);
            if(status== Status.Normal && couponID > 0)
            {
                update = update.Set(nameof(PromotionSign.CouponID),couponID);
            }
           return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 更改报名状态
        /// </summary>
        /// <param name="id">报名表ID</param>
        /// <param name="status">更改状态</param>
        /// <returns></returns>
        public async Task ModifySignStatusV2(long id, Status status, long couponID = 0)
        {
            var filter = Filter.Eq(nameof(PromotionSign.ID), id);
            var update = Update.Set(nameof(PromotionSign.Status), status);
            if (status == Status.Normal && couponID > 0)
            {
                update = update.Set(nameof(PromotionSign.CouponID), couponID);
            }
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 报名记录导出


        /// <summary>
        /// 查询导出数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="startTime">报名开始时间</param>
        /// <param name="endTime">报名结束时间</param>
        /// <param name="auditStatus">审核状态</param>
        /// <param name="IsConsumed">入场券是否已核销</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sessionStartTime">场次开始时间</param>
        /// <param name="sessionEndTime">场次结束时间</param>
        /// <param name="isNormal">是否查询报名成功的券</param>
        /// <returns></returns>
        public async Task<long> GetExportSignCount(long mallID, DateTime? startTime, DateTime? endTime, AuditStatus? auditStatus, bool? IsConsumed, long? promotionID, DateTime? sessionStartTime = null, DateTime? sessionEndTime = null, bool? isNormal = true)
        {
            var filter = GetExportListFilter(mallID, startTime, endTime, auditStatus, IsConsumed, promotionID,sessionStartTime:sessionStartTime,sessionEndTime:sessionEndTime, isNormal: isNormal);
            var count = await base.CountAsync(filter);
            return count;
        }


        /// <summary>
        /// 活动报名列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="StartTime">活动报名开始时间</param>
        /// <param name="EndTime">活动报名结束时间</param>
        /// <param name="promotionName">活动名称</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param> 
        public async Task<List<PromotionSign>> GetExportSignList(long mallID, DateTime? startTime, DateTime? endTime, AuditStatus? auditStatus, 
            bool? IsConsumed, long? promotionID, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10, DateTime? 
            sessionStartTime = null, DateTime? sessionEndTime = null, bool? isNormal = true)
        {
            var filter = GetExportListFilter(mallID: mallID, startTime: startTime, endTime: endTime, auditStatus: auditStatus, IsConsumed: IsConsumed,
                promotionID: promotionID, sessionStartTime: sessionStartTime, sessionEndTime: sessionEndTime, isNormal: isNormal);

            #region 排序字段
            SortDefinition<PromotionSign> sort = null;
            switch (sf)
            {
                case "_id":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.ID) : PromotionSignRepo.Sort.Ascending(t => t.ID);
                    break;
                case "SignTime":
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.SignTime) : PromotionSignRepo.Sort.Ascending(t => t.SignTime);
                    break;
                default:
                    sort = sd == "desc" ? PromotionSignRepo.Sort.Descending(t => t.ID) : PromotionSignRepo.Sort.Ascending(t => t.ID);
                    break;
            }
            #endregion

            #region 包含字段
            var projection = Projection.Include(nameof(PromotionSign.UID))
                                     .Include(nameof(PromotionSign.CardNo))
                                     .Include(nameof(PromotionSign.UserName))
                                     .Include(nameof(PromotionSign.Mobile))
                                     .Include(nameof(PromotionSign.PSingleFieldValueList))
                                     .Include(nameof(PromotionSign.SignTime))
                                     .Include(nameof(PromotionSign.Version))
                                     .Include(nameof(PromotionSign.SessionStartTime))
                                     .Include(nameof(PromotionSign.SessionEndTime))
                                     .Include(nameof(PromotionSign.AuditStatus))
                                     .Include(nameof(PromotionSign.IsConsumed))
                                     .Include(nameof(PromotionSign.SignSource))
                                     .Include(nameof(PromotionSign.UpdateTime))
                                     .Include(nameof(PromotionSign.Updator))
                                     .Include(x => x.PromotionID)
                                     .Include(nameof(PromotionSign.AuditOperator))
                                     .Include(nameof(PromotionSign.AuditOperatorID));
            #endregion

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, projection: projection, sort: sort, limit: limit, skip: skip);
        }


        /// <summary>
        /// 查询条件拼接
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="startTime">报名开始时间</param>
        /// <param name="endTime">报名结束时间</param>
        /// <param name="auditStatus">审核状态</param>
        /// <param name="IsConsumed">入场券是否已核销</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sessionStartTime">场次开始时间</param>
        /// <param name="sessionEndTime">场次结束时间</param>
        /// <param name="isNormal">是否查询报名成功的券</param>
        /// <returns></returns>
        FilterDefinition<PromotionSign> GetExportListFilter(long mallID, DateTime? startTime, DateTime? endTime, AuditStatus? auditStatus, bool? IsConsumed, long? promotionID, DateTime? sessionStartTime = null, DateTime? sessionEndTime = null, bool? isNormal = true)
        {
            List<FilterDefinition<PromotionSign>> filterList = new List<FilterDefinition<PromotionSign>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (promotionID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PromotionID, promotionID.Value));
            }
            filterList.Add(Filter.Ne(x => x.IsInValidate, true));

            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.SignTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.SignTime, endTime.Value));
            }
            if (sessionStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.SessionStartTime, sessionStartTime.Value));
            }
            if (sessionEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.SessionStartTime, sessionEndTime.Value));
            }
            if (auditStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.AuditStatus, auditStatus.Value));
            }
            if (IsConsumed.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.IsConsumed, IsConsumed.Value));
            }
            if (isNormal.HasValue)
            {
                if (isNormal.Value)
                {
                    filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
                }
            }

            var filter = Filter.And(filterList);

            return filter;
        }

        #endregion

        #region 获取待审核活动报名数量
        /// <summary>
        /// 获取待审核活动报名数量
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<Tuple<long, long>> GetPromotionSignCount(long mallId, List<long> promotionIDList)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(PromotionSign.MallID), mallId));
            filter = Filter.And(filter, Filter.In(nameof(PromotionSign.PromotionID), promotionIDList));
            filter = Filter.And(filter, Filter.Eq(nameof(PromotionSign.AuditStatus), Mall.Enum.AuditStatus.NotAudit));

            //查询当前条件下数据的数量
            var PromotionSignCount = await this.GetListAsync(filter: filter, sort: Sort.Descending(nameof(PromotionSign.PromotionID)));
            var promotionSignGroup = PromotionSignCount.GroupBy(x => x.PromotionID);
            //报名未审核的活动数量
            var count = promotionSignGroup.Count();
            long promotionID = 0;
            //取第一个活动ID
            if (promotionSignGroup.Count() > 0)
            {
                var signEn = promotionSignGroup.ToList().FirstOrDefault();
                if (signEn != null && signEn.Key > 0)
                {
                    promotionID = signEn.FirstOrDefault().PromotionID;
                }
            }
            return new Tuple<long, long>(count, promotionID);
        }
        #endregion

        #region 优化查询
        public async Task FindAndUpdateConsumedState(long mallID,long userID,long CouponID,DateTime operatorTime,string operatorShopName)
        {
            //FindOneAndUpdateAsync(x => x.MallID == model.MallID && x.UID == model.UserID && x.CouponID == model.CouponID && (x.AuditStatus == AuditStatus.AuditYes || x.AuditStatus == null)
            //       && !x.IsConsumed && x.CouponID > 0,
            //       PromotionSignRepo.Update.Set(x => x.IsConsumed, true).Set(x => x.ConsumeTime, model.OperatorTime)
            //       .Set(x => x.ConsumeOperator, model.OperatorShopName));

            var enumList = new List<AuditStatus?>();
            enumList.Add(AuditStatus.AuditYes);
            enumList.Add(null);
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.CouponID,CouponID),
                                Filter.Eq(x => x.IsConsumed,false),
                                Filter.Gt(x => x.CouponID,0),
                                Filter.In(x => x.AuditStatus, enumList)
                );
            var update = Update.Set(x => x.IsConsumed, true)
                               .Set(x => x.ConsumeTime, operatorTime)
                               .Set(x => x.ConsumeOperator, operatorShopName);
           await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PromotionSign> ModifySignStatusErr(long id)
        {
            var filter = Filter.Eq(nameof(PromotionSign.ID), id);
            var update = Update.Set(nameof(PromotionSign.AuditStatus),  AuditStatus.Cancelled);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }


        #region 查询报名数据，返回需要的
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="signID"></param>
        /// <returns></returns>
        public async Task<PromotionSign> GetSignDetail(long signID)
        {
            var filter = Filter.Eq(x => x.ID, signID);
            var projection = Projection.Include(x => x.PSingleFieldValueList);
            return await base.GetAsync(filter:filter,projection:projection);
        }
        /// <summary>
        /// 查询集合
        /// </summary>
        /// <param name="signIdList"></param>
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetSignsByIds(List<long> signIdList)
        {
            var filter = Filter.In(x => x.ID, signIdList);
            var projection = Projection.Include(x => x.PSingleFieldValueList);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion


        #region 支付回调
        /// <summary>
        /// 查询报名记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public Task<PromotionSign> GetByOtherID(long mallID, long promotionID, long sessionID, long userID)
        {
            var filter = Filter.Eq(nameof(PromotionSign.MallID), mallID) & Filter.Eq(nameof(PromotionSign.PromotionID), promotionID)
                & Filter.Eq(nameof(PromotionSign.SessionID), sessionID) & Filter.Eq(nameof(PromotionSign.UID), userID);
            return GetAsync(filter: filter, sort: Sort.Descending(nameof(PromotionSign.ID)), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        #region 查询活动报名记录列表
        /// <summary>
        /// 查询活动报名记录列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="signIDList">报名记录ID</param>
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetSignList(long mallID, long promotionID, List<long> signIDList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.In(x => x.ID, signIDList)
                );
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.SignTime)
                                       .Include(x => x.SessionID)
                                       .Include(x => x.SessionStartTime)
                                       .Include(x => x.UID)
                                       .Include(x => x.SessionDay);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 把报名数据无效数据字段改为有效
        /// <summary>
        /// 把报名数据无效数据字段改为有效
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="signIdList">报名ID集合</param>
        /// <param name="type">1、审核状态改为未审核</param>
        /// <returns></returns>
        public async Task ModifySignInValidate(long mallID, long promotionID, long userID, List<long> signIdList, int type = 0)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.UID, userID),
                                Filter.In(x => x.ID, signIdList)
                );
            var update = Update.Set(x => x.IsInValidate, false);
            if (type == 1)
            {
                update = update.Set(x => x.AuditStatus,Mc.Mall.Enum.AuditStatus.NotAudit);
            }

            await base.UpdateManyAsync(filter: filter, update: update);
        }

        #endregion
        #region 退库存之后把报名记录状态更改为已删除
        /// <summary>
        /// 退库存之后把报名记录状态更改为已删除
        /// </summary>
        /// <param name="id">报名表ID</param>
        /// <returns></returns>
        public async Task ModifySignStatus(long id)
        {
            var filter = Filter.Eq(nameof(PromotionSign.ID), id);
            var update = Update.Set(nameof(PromotionSign.Status),Mc.Mall.Enum.Status.Deleted);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion
        #endregion

    }
}
