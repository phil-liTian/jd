using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.ClientApp.ActivityEntity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动报名记录
    /// </summary>
    public class PromotionSignRepo : MallSPBaseRepository_Mongo<PromotionSign, long>
    {
        /// <summary>
        /// 根据商场ID与(活动、优惠)ID查询报名数量
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="pid">(活动、优惠)ID</param>
        /// <returns></returns>
        public Task<long> GetCountByPID(long mid, long pid)
        {
            return CountAsync(x => x.PromotionID == pid && x.MallID == mid && (x.AuditStatus == null || x.AuditStatus == Enum.AuditStatus.AuditYes) && x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 判断是否已经报名
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<bool> IsSignUp(long mid, long pid, long uid)
        {
            var model = await GetAsync(x => x.UID == uid && x.MallID == mid && x.PromotionID == pid &&x.Status == Enum.Status.Normal);
            if (model != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 获取报名信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<PromotionSign> SignUpInfo(long mid, long pid, long uid)
        {
            var model = await GetAsync(x => x.UID == uid && x.MallID == mid && x.PromotionID == pid && x.Status == Enum.Status.Normal);
            return model;
        }

        /*
         *v2新写方法
         */

        /// <summary>
        /// 根据商场ID与(活动、优惠)ID查询报名数量
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="pid">活动ID</param>
        /// <param name="sessionId">场次ID</param>
        /// <returns></returns>
        public Task<long> GetAuditCountByPID(long mid, long pid, long sessionId)
        {
            return CountAsync(x => x.PromotionID == pid && x.MallID == mid && (x.AuditStatus == null || x.AuditStatus == Enum.AuditStatus.AuditYes) && x.SessionID == sessionId && x.Status == Enum.Status.Normal);
        }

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
            var filter = Filter.Eq(nameof(PromotionSign.UID), userID) & Filter.Eq(nameof(PromotionSign.MallID), mallID) & Filter.Eq(nameof(PromotionSign.PromotionID), promotionID)
                & Filter.Eq(nameof(PromotionSign.SessionID), sessionID);
            return GetAsync(filter: filter, sort: Sort.Descending(nameof(PromotionSign.ID)), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        #region 查询用户报名记录
        /// <summary>
        /// 查询用户活动下所有场次报名记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public Task<List<PromotionSign>> GetListByOtherID(long mallID, long promotionID, long userID)
        {
            var filter = Filter.Eq(nameof(PromotionSign.UID), userID) & Filter.Eq(nameof(PromotionSign.MallID), mallID) & Filter.Eq(nameof(PromotionSign.PromotionID), promotionID)
                & Filter.Ne(nameof(PromotionSign.Status), Enum.Status.Deleted);
            return GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询用户活动下所有场次报名记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public Task<List<PromotionSign>> GetListByOtherID_Cycle(long mallID, long promotionID, long userID,List<long> sessionIDList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.PromotionID,promotionID),
                                Filter.In(x => x.SessionID,sessionIDList),
                                Filter.Ne(x => x.Status, Enum.Status.Deleted)
                );
            return GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询用户活动下所有已报名的场次，包括待审核和已审核
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public Task<List<PromotionSign>> GetUserSignList(long mallID, long promotionID, long userID)
        {
            var filter = Filter.Eq(nameof(PromotionSign.UID), userID) & Filter.Eq(nameof(PromotionSign.MallID), mallID) & Filter.Eq(nameof(PromotionSign.PromotionID), promotionID)
                & Filter.Ne(nameof(PromotionSign.Status), Enum.Status.Deleted) 
                & Filter.Ne(nameof(PromotionSign.AuditStatus), Enum.AuditStatus.AuditNo);
            return GetListAsync(filter: filter);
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
            var update = Update.Set(nameof(PromotionSign.Status), Enum.Status.Deleted);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        /// <summary>
        /// 获取报名信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<PromotionSign> SignUpInfoV2(long mid, long pid, long uid)
        {
            var model = await GetAsync(x => x.UID == uid && x.MallID == mid && x.PromotionID == pid && x.Status != Enum.Status.Deleted);
            return model;
        }

        /// <summary>
        /// 根据商场ID与(活动、优惠)ID查询报名数量
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="pid">(活动、优惠)ID</param>
        /// <returns></returns>
        public Task<long> GetCountByPIDV2(long mid, long pid)
        {
            return CountAsync(x => x.PromotionID == pid && x.MallID == mid &&(x.AuditStatus == null || x.AuditStatus == Enum.AuditStatus.AuditYes) && x.Status != Enum.Status.Deleted);
        }

        /// <summary>
        /// 获取多场次报名场次数量
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="pid">活动ID</param>
        /// <param name="sidList">场次ID集合</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public async Task<long> GetEffectiveSessionSignCount(long mid, long pid, List<long> sidList, long uid)
        {
            var filter = Filter.Eq(nameof(PromotionSign.UID), uid) & Filter.Eq(nameof(PromotionSign.MallID), mid) & Filter.Eq(nameof(PromotionSign.PromotionID), pid)
                & Filter.In(nameof(PromotionSign.SessionID), sidList) & Filter.Ne(nameof(PromotionSign.Status), Enum.Status.Deleted);
            return await base.CountAsync(filter: filter);
        }

        #region 查询报名数据
        /// <summary>
        /// 查询报名数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="promotionId"></param>
        /// <param name="sessionId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<PromotionSign> GetSignListBySomeID(long mallId, long promotionId, long sessionId, long userId)
        {
            var filter = Filter.Eq(nameof(PromotionSign.UID), userId) & Filter.Eq(nameof(PromotionSign.MallID), mallId) & Filter.Eq(nameof(PromotionSign.PromotionID), promotionId)
                & Filter.Eq(nameof(PromotionSign.SessionID), sessionId);
            var sort = Sort.Descending(nameof(PromotionSign.ID));
            return await base.GetAsync(filter: filter, sort: sort);
        }

        #endregion

        #region 获取活动前N名报名人简略信息
        /// <summary>
        /// 获取活动前N名报名人简略信息
        /// </summary>
        /// <param name="mallId">商场id</param>
        /// <param name="promotionId">活动id</param>
        /// <param name="limit">需求几条数据</param>
        /// <param name="isNewest">是否最新</param>
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetSignListSimple(long mallId, long promotionId,int limit = 3,bool isNewest = false)
        {
            var filter = Filter.Where(x => x.PromotionID == promotionId && x.MallID == mallId && (x.AuditStatus == null || x.AuditStatus == Enum.AuditStatus.AuditYes) && x.Status == Enum.Status.Normal);
            var projection = Projection
                .Include(nameof(PromotionSign.UID))
                .Include(nameof(PromotionSign.Mobile))
                .Include(nameof(PromotionSign.UserName))
                .Include(nameof(PromotionSign.Avatar));
            var sort = Sort.Ascending(nameof(PromotionSign.ID));
            if(isNewest)
            {
                sort = Sort.Descending(x => x.ID);
            }
            return await base.GetListAsync(filter: filter, projection: projection,sort: sort, limit: limit);
        }
        #endregion


        #region 获取商场下活动下时间段内的报名成功记录
        /// <summary>
        /// 获取商场下活动下时间段内的报名成功记录
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="pidList">活动ID</param>
        /// <param name="uid">用户</param>
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetEffectiveListInMall(long mallId,List<long> pidList,long uid)
        {
            var filter = Filter.Eq(nameof(PromotionSign.UID), uid) & Filter.Eq(nameof(PromotionSign.MallID), mallId) & 
                         Filter.In(nameof(PromotionSign.PromotionID), pidList) & Filter.Ne(nameof(PromotionSign.Status), Enum.Status.Deleted) &
                         Filter.Where(x => x.AuditStatus == null || x.AuditStatus == Enum.AuditStatus.AuditYes) &
                         Filter.Eq(x => x.IsInValidate,false);
            var projection = Projection.Include(x => x.SignTime)
                                       .Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime)
                                       .Include(x => x.SessionID)
                                       .Include(x => x.PromotionID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #endregion


        #region V3

        #region 查询活动下所有有效的报名记录
        /// <summary>
        /// 查询活动下所有有效的报名记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetPromotionSigns(long mallID,long promotionID,long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.PromotionID,promotionID),
                                Filter.Eq(x => x.Status, Enum.Status.Normal),
                                Filter.Where(x => x.AuditStatus== null || x.AuditStatus.Value == Enum.AuditStatus.AuditYes || x.AuditStatus.Value == Enum.AuditStatus.NoNeedAudit)
                );
            var projection = Projection.Include(x => x.PromotionID)
                                       .Include(x => x.SessionID)
                                       .Include(x => x.MallID)
                                       .Include(x => x.UID)
                                       .Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #endregion

        #region 批量修改此次报名记录的扣减积分值
        /// <summary>
        /// 批量修改此次报名记录的扣减积分值
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="signIdList">报名ID集合</param>
        /// <param name="deductionBonus">扣减积分值</param>
        /// <returns></returns>
        public async Task ModifySignDeductionBonus(long mallID, long promotionID,long userID,List<long> signIdList,double deductionBonus)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID,promotionID),
                                Filter.In(x => x.ID, signIdList)
                );
            var update = Update.Set(x => x.DeductionBonus,deductionBonus);

            await base.UpdateManyAsync(filter: filter, update: update);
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
        public async Task ModifySignInValidate(long mallID, long promotionID, long userID, List<long> signIdList,int type=0)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.In(x => x.ID, signIdList)
                );
            var update = Update.Set(x => x.IsInValidate, false);
            if(type==1)
            {
                update = update.Set(x => x.AuditStatus, Enum.AuditStatus.NotAudit);
            }

            await base.UpdateManyAsync(filter: filter, update: update);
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
        public async Task<List<PromotionSign>> GetSignList(long mallID,long promotionID,List<long> signIDList)
        {
            var filter = Filter.And(
                                Filter.In(x => x.ID, signIDList),
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.PromotionID,promotionID)
                );
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.SignTime)
                                       .Include(x => x.SessionID)
                                       .Include(x => x.SessionStartTime)
                                       .Include(x => x.UID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询报名记录返回特定字段
        /// <summary>
        /// 查询用户活动下所有已报名的场次，包括待审核和已审核
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public Task<List<PromotionSign>> GetUserSignListBy(long mallID, long promotionID, long userID)
        {
            var filter = Filter.Eq(nameof(PromotionSign.UID), userID) & Filter.Eq(nameof(PromotionSign.MallID), mallID) & Filter.Eq(nameof(PromotionSign.PromotionID), promotionID)
                & Filter.Ne(nameof(PromotionSign.Status), Enum.Status.Deleted)
                & Filter.Ne(nameof(PromotionSign.AuditStatus), Enum.AuditStatus.AuditNo);
            var projection = Projection.Include(x => x.PromotionID)
                                       .Include(x => x.MallID)
                                       .Include(x => x.SessionID)
                                       .Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime)
                                       .Include(x => x.UID);
            return GetListAsync(filter: filter);
        }
        #endregion

        #region 修改报名记录状态
        public async Task ResetSignRecord(long mallID,long promotionID,long userID, List<long> signIdList)
        {
            var filter = Filter.And(
                                 Filter.In(x => x.ID, signIdList),
                                 Filter.Eq(x => x.UID, userID),
                                 Filter.Eq(x => x.MallID, mallID),
                                 Filter.Eq(x => x.PromotionID, promotionID)
                 );
            var update = Update.Set(x => x.Status, Enum.Status.Deleted).Set(x => x.IsInValidate, true);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #endregion

        #region 获取我参加的记录
        public async Task<List<PromotionSign>> GetMySignList(long mallID,long userId,int pageIndex=1,int pageSize=10)
        {
            var versionList = new List<int>() { 0, 1 };

            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userId),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.Version, versionList)
                );
            var projection = Projection.Include(x => x.PromotionID).Include(x => x.AuditStatus);
            var sort = Sort.Descending(x => x.ID);
            var _skip= (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, projection: projection, sort: sort, limit: pageSize, skip: _skip);
            //await promotionSignRepo.GetListAsync(, sortExp: s => s.ID, sortType: SortType.Descending, limit: pageSize, );
        }
        #endregion

        /// <summary>
        /// 获取我的报名信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<PromotionSign> SignUpInfoV3(long mid, long pid, long uid)
        {
            var auditStatusList = new List<Enum.AuditStatus?>() {
             null,
             Enum.AuditStatus.NotAudit,
             Enum.AuditStatus.NoNeedAudit,
             Enum.AuditStatus.AuditYes
            };
            var model = await GetAsync(x => x.UID == uid && x.MallID == mid && x.PromotionID == pid && x.Status != Enum.Status.Deleted && auditStatusList.Contains(x.AuditStatus));
            return model;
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
                                Filter.Eq(x => x.Status, Enum.Status.Normal)
                );
            var projection = Projection.Include(x => x.CouponID)
                                       .Include(x => x.IsConsumed);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询报名ID
        /// <summary>
        /// 通过VCode查询数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="vcodeList">VCode集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSign>> GetSignListByCouponIds(long mallID,long userID,List<long> couponIDList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.CouponID, couponIDList)
                );
            var projection = Projection.Include(x => x.ID).Include(x => x.PromotionID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 修改报名信息
        /// <summary>
        /// 修改报名信息
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="couponID">券ID</param>
        /// <returns></returns>
        public async Task ModifySignInfo(long id,long sessionID,long couponID)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.SessionID, sessionID)
                               .Set(x => x.CouponID, couponID);
            await base.UpdateOneAsync(filter, update);
        }

        #endregion

        public async Task Revise()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, 5406367),
                                Filter.Eq(x => x.Status, Enum.Status.Freezed)
                );
            var update = Update.Set(x => x.CouponID, 1215735926).Set(x => x.Status, Enum.Status.Normal);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 清理
        /// </summary>
        /// <param name="signIds"></param>
        /// <returns></returns>
        public async Task ClearSigns(List<long> signIds)
        {
            var filter = Filter.In(x => x.ID, signIds);
            await base.DeleteManyAsync(filter);
        }
    }
}
