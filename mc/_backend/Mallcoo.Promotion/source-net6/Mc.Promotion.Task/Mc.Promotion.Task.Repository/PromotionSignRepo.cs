using Mc.Promotion.ActivityEntity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 报名记录
    /// </summary>
    public class PromotionSignRepo : MallSPBaseRepository_Mongo<PromotionSign, long>
    {
        #region 更改报名状态
        /// <summary>
        /// 更改报名状态
        /// </summary>
        /// <param name="id">报名表ID</param>
        /// <param name="status">更改状态</param>
        /// <returns></returns>
        public async Task<PromotionSign> ModifySignStatus(long id, Status status, long couponID = 0)
        {
            var filter = Filter.Eq(nameof(PromotionSign.ID), id);
            var update = Update.Set(nameof(PromotionSign.Status), status);
            if (status == Status.Normal && couponID > 0)
            {
                update = update.Set(nameof(PromotionSign.CouponID), couponID);
            }
            // 不知道之前设计 所以暂时不做修改 已取消的报名记录也展示出来，若不需要展示 直接放开就可以了
           /* else if(status == Status.Deleted)
            {
                update = update.Set(x => x.IsInValidate,true);
            }*/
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

        #region 查询报名记录
        /// <summary>
        /// 查询一条自动审核不通过数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        public async Task<PromotionSign> GetSignNotPass(long id,DateTime nowTime)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID,id),
                                Filter.Eq(x => x.AuditStatus, AuditStatus.NotAudit)
                );
            var update = Update.Set(x => x.AuditStatus, AuditStatus.AuditNo)
                               .Set(x => x.AuditTime, nowTime)
                               .Set(x => x.AuditOperator, "自动审核")
                               .Set(x => x.IsAutoCheck, true);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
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
            var filter = GetExportListFilter(mallID, startTime, endTime, auditStatus, IsConsumed, promotionID, sessionStartTime: sessionStartTime, sessionEndTime: sessionEndTime, isNormal: isNormal);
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
                                     .Include(nameof(PromotionSign.CardTypeId))
                                     .Include(nameof(PromotionSign.CardTypeName))
                                     .Include(x => x.SessionName)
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

        #region 优化查询
        public PromotionSign FindAndUpdateConsumedState(long mallID, long userID, long CouponID, DateTime operatorTime, string operatorShopName)
        {
            var enumList = new List<AuditStatus?>();
            enumList.Add(AuditStatus.AuditYes);
            enumList.Add(null);
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.CouponID, CouponID),
                                Filter.Eq(x => x.IsConsumed, false),
                                Filter.Gt(x => x.CouponID, 0),
                                Filter.In(x => x.AuditStatus, enumList)
                );
            var update = Update.Set(x => x.IsConsumed, true)
                               .Set(x => x.ConsumeTime, operatorTime)
                               .Set(x => x.ConsumeOperator, operatorShopName);
            return base.FindOneAndUpdate(filter: filter, update: update);
        }
        /// <summary>
        /// 撤销核销监听
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="CouponID"></param>
        /// <param name="operatorTime"></param>
        /// <param name="operatorName"></param>
        public PromotionSign RevokeConsumedState(long mallID, long userID, long CouponID, DateTime operatorTime, string operatorName)
        {
            var enumList = new List<AuditStatus?>();
            enumList.Add(AuditStatus.AuditYes);
            enumList.Add(null);
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.CouponID, CouponID),
                                Filter.Eq(x => x.IsConsumed, true),
                                Filter.Gt(x => x.CouponID, 0),
                                Filter.In(x => x.AuditStatus, enumList)
                );
            var update = Update.Set(x => x.IsConsumed, false)
                               .Set(x => x.ConsumeTime, operatorTime)
                               .Set(x => x.ConsumeOperator, operatorName);
           return base.FindOneAndUpdate(filter: filter, update: update);
        }
        #endregion



        #region 根据条件修改
        /// <summary>
        /// 根据条件修改推送状态
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task ModifyPushStatus(long mallID,long promotionID,long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.UID, userID)
                );            
            var update = Update.Set(x => x.IsPush, true);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        public async Task<List<PromotionSign>> GetFreezedSignList(DateTime nowTime)
        {
            //GetListAsync(x => x.Status == Status.Freezed && x.Version != 2 && x.SignTime <= nowTime.AddMinutes(-5))
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, Status.Freezed),
                                Filter.Ne(x => x.Version,2),
                                Filter.Lte(x => x.SignTime,nowTime.AddMinutes(-5))
                );
            return await base.GetListAsync(filter: filter);
        }


        /// <summary>
        /// 手动取消订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PromotionSign> CancelOrder(long id)
        {
            var filter = Filter.Eq(nameof(PromotionSign.ID), id);
            var update = Update.Set(nameof(PromotionSign.AuditStatus), AuditStatus.Cancelled);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #region 根据Id查询报名数据
        /// <summary>
        /// 根据Id查询报名数据
        /// </summary>
        /// <param name="signId">报名ID</param>
        /// <returns></returns>
        public async Task<PromotionSign> GetSignData(long signId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, signId),
                                Filter.Eq(x => x.Status, Status.Normal)
                );
            var projection = Projection.Include(x => x.CouponID)
                                       .Include(x => x.IsConsumed);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 支付回调

        #region 查询报名记录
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
        #endregion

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
                update = update.Set(x => x.AuditStatus, Mc.Mall.Enum.AuditStatus.NotAudit);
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
            var update = Update.Set(nameof(PromotionSign.Status), Mc.Mall.Enum.Status.Deleted);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion
    }
}
