using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class PromotionSignRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.PromotionSign, long>
    {

        /// <summary>
        /// 场次是否有人报名
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<bool> ExistsSign(long sessionId)
        {
            return await ExistsAsync(o=>o.SessionID==sessionId && o.Status!=Status.Deleted);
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
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetList(long mallID, DateTime? startTime, DateTime? endTime, AuditStatus? auditStatus, bool? IsConsumed, long? promotionID, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10, DateTime? sessionStartTime=null, DateTime? sessionEndTime=null, bool? isNormal = true)
        {
            var filter = GetListFilter(mallID, startTime, endTime,auditStatus, IsConsumed, promotionID, sessionStartTime, sessionEndTime,isNormal);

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


            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;

            var projection = Projection.Exclude(nameof(PromotionSign.IsMultiSession))
                                  .Exclude(nameof(PromotionSign.PromotionName))
                                  .Exclude(nameof(PromotionSign.IsPush))
                                  .Exclude(nameof(PromotionSign.AuditTime))
                                  .Exclude(nameof(PromotionSign.IsAutoCheck))
                                  .Exclude(nameof(PromotionSign.ConsumeTime))
                                  .Exclude(nameof(PromotionSign.ConsumeOperatorID))
                                  .Exclude(nameof(PromotionSign.ConsumeOperator))
                                  .Exclude(nameof(PromotionSign.CouponID))
                                  .Exclude(nameof(PromotionSign.Vcode))
                                  .Exclude(nameof(PromotionSign.Status))
                                  .Exclude(nameof(PromotionSign.DeductionBonus))
                                  .Exclude(nameof(PromotionSign.IdentityID))
                                  .Exclude(nameof(PromotionSign.SessionID))
                                  .Exclude(nameof(PromotionSign.IsInValidate))
                                  .Exclude(nameof(PromotionSign.CouponSysType));



            var list = await GetListAsync(filter,projection: projection, sort: sort, limit: limit, skip: skip);
            return list;
        }

        /// <summary>
        /// 活动报名数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ID">活动ID</param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, List<AuditStatus> auditStatus, long? promotionID)
        {
            List<FilterDefinition<PromotionSign>> filterList = new List<FilterDefinition<PromotionSign>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (promotionID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PromotionID, promotionID.Value));
            }
            if (auditStatus!=null&& auditStatus.Count>0)
            {
                filterList.Add(Filter.In(nameof(PromotionSign.AuditStatus), auditStatus));
            }
            var filter = Filter.And(filterList);
            var count = await CountAsync(filter);
            return count;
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
        public async Task<long> GetCount(long mallID, DateTime? startTime, DateTime? endTime, AuditStatus? auditStatus, bool? IsConsumed, long? promotionID, bool? isNormal = true, DateTime? sessionStartTime = null, DateTime? sessionEndTime = null)
        {
            var filter = GetListFilter(mallID, startTime, endTime, auditStatus, IsConsumed, promotionID,sessionStartTime:sessionStartTime,sessionEndTime:sessionEndTime, isNormal: isNormal);
            var count = await CountAsync(filter);
            return count;
        }

        FilterDefinition<PromotionSign> GetListFilter(long mallID, DateTime? startTime, DateTime? endTime,AuditStatus? auditStatus, bool? IsConsumed, long? promotionID, DateTime? sessionStartTime=null, DateTime? sessionEndTime=null,bool? isNormal=true )
        {
            List<FilterDefinition<PromotionSign>> filterList = new List<FilterDefinition<PromotionSign>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (promotionID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PromotionID, promotionID.Value));
            }
            filterList.Add(Filter.Ne(x =>x.IsInValidate, true));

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


        #region 获取待审核活动报名数量
        /// <summary>
        /// 获取待审核活动报名数量
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<Tuple<long,long>> GetPromotionSignCount(long mallId,List<long> promotionIDList)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(PromotionSign.MallID), mallId));
            filter = Filter.And(filter, Filter.In(nameof(PromotionSign.PromotionID), promotionIDList));
            filter = Filter.And(filter, Filter.Eq(nameof(PromotionSign.AuditStatus), Mc.Mall.Enum.AuditStatus.NotAudit));

            //查询当前条件下数据的数量
            var PromotionSignCount = await this.GetListAsync(filter: filter,sort:Sort.Descending(nameof(PromotionSign.PromotionID)));
            var promotionSignGroup = PromotionSignCount.GroupBy(x => x.PromotionID);
            //报名未审核的活动数量
            var count = promotionSignGroup.Count();
            long promotionID = 0;
            //取第一个活动ID
            if (promotionSignGroup.Count() > 0)
            {
                var signEn = promotionSignGroup.ToList().FirstOrDefault();
                if(signEn!=null && signEn.Key>0)
                {
                    promotionID= signEn.FirstOrDefault().PromotionID;
                }                
            }
            return new Tuple<long, long>(count, promotionID);
        }
        #endregion

        #region 修改用户数据 -- 恒隆集团刷数据
        public async Task UpdateUserID(long mallID,long oldUserID,long newUserID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UID,oldUserID),
                                Filter.Eq(x => x.MallID,mallID)
                );
            var update = Update.Set(x => x.UID, newUserID);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改报名状态
        /// <summary>
        /// 修改报名状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="currentStatus">当前状态</param>
        /// <param name="afterStatus">修改后状态</param>
        /// <returns></returns>
        public async Task<PromotionSign> ModifySignStatus(long id, AuditStatus currentStatus, AuditStatus afterStatus)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.AuditStatus, currentStatus)
                );
            var update = Update.Set(x => x.AuditStatus, afterStatus);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion
    }
}
