using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 场次信息
    /// </summary>
    public class PromotionSessionRepo : MallSPBaseRepository_Mongo<PromotionSession, long>
    {
        #region 查询场次信息数据
        /// <summary>
        /// 查询场次信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionId"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionList(long mallId,long promotionId)
        {
            var filter = Filter.Eq(nameof(PromotionSession.PromotionID), promotionId) & Filter.Eq(nameof(PromotionSession.MallID), mallId) & Filter.Eq(nameof(PromotionSession.IsDel), false);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询有效的场次信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionId"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetEffectiveSessionList(long mallId, long promotionId)
        {
            var filter = Filter.Eq(nameof(PromotionSession.PromotionID), promotionId) & Filter.Eq(nameof(PromotionSession.MallID), mallId)
                       & Filter.Gt(nameof(PromotionSession.SessionEndTime), DateTime.Now)
                       & Filter.Eq(nameof(PromotionSession.IsDel), false);
                       //& Filter.Gt(nameof(PromotionSession.RemainCount),0) ;
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询有效的场次信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionId"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetEffectiveCycleSessionList(long mallId, long promotionId)
        {
            var filter = Filter.Eq(nameof(PromotionSession.PromotionID), promotionId) & Filter.Eq(nameof(PromotionSession.MallID), mallId)
                       & Filter.Eq(nameof(PromotionSession.IsDel), false)
                       //& Filter.Eq(x => x.CycleStatus, 0)
                       //& Filter.Eq(x => x.IsExpire, false)
                       ;
            // & Filter.Gt(nameof(PromotionSession.SessionEndTime), DateTime.Now);
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 修改剩余库存数据
        /// <summary>
        /// 修改剩余库存
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <param name="storeCount">次数</param>
        /// <returns></returns>
        public async Task ModifySessionStore(long id, int storeCount)
        {
            var filter = Filter.Eq(nameof(PromotionSession.ID), id);
            if (storeCount < 0)
            {
                filter = filter & Filter.Gte(nameof(PromotionSession.RemainCount), (0 - storeCount));
            }
            var update = Update.Inc(nameof(PromotionSession.RemainCount), storeCount);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 获取有效的场次信息
        /// <summary>
        /// 获取有效的场次信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionIdList">活动ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetAllSessionList(long mallId, List<long> promotionIdList)
        {
            var filter = Filter.Eq(nameof(PromotionSession.MallID), mallId) & Filter.Where(x => promotionIdList.Contains(x.PromotionID))
                     & Filter.Eq(nameof(PromotionSession.IsDel), false) & Filter.Gt(nameof(PromotionSession.RemainCount), 0)
                     & Filter.Gt(nameof(PromotionSession.SessionEndTime), DateTime.Now);
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 根据条减查询场次信息数据
        /// <summary>
        /// 根据条减查询场次信息数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sessionIDList">场次集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetSessionList(long mallID,long promotionID,List<long> sessionIDList,bool isCycleSession = false)
        {
            var filter =Filter.And(
                               Filter.In(x => x.ID, sessionIDList),
                               Filter.Eq(x => x.MallID, mallID),
                               Filter.Eq(x => x.PromotionID, promotionID),
                               Filter.Eq(x =>x.IsDel, false));
            if (isCycleSession)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CycleStatus,0)
                    );
            }
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.MallID)
                                       .Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime)
                                       .Include(x => x.EnterStartTime)
                                       .Include(x => x.RemainCount)
                                       .Include(x => x.Name);

            return await base.GetListAsync(filter: filter);
        }

        #endregion

        #region 增加场次的剩余库存
        /// <summary>
        /// 增加场次的剩余库存【不需要及时返回结果】
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <param name="addCount">增加次数</param>
        /// <returns></returns>
        public async Task ModifySessionRemainCount(long id,int addCount,bool isCycleSession=false)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Inc(x => x.RemainCount, addCount);
            if (isCycleSession)
            {
                update = update.Inc(x => x.UseCount, -addCount);
            }
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 获取活动下的场次信息
        /// <summary>
        /// 获取有效的场次信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionIdList">活动ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetAllSessionListV2(long mallId, List<long> promotionIdList)
        {
            //var filter = Filter.Eq(nameof(PromotionSession.MallID), mallId) & Filter.Where(x => promotionIdList.Contains(x.PromotionID))
            //         & Filter.Eq(nameof(PromotionSession.IsDel), false) & Filter.Gt(nameof(PromotionSession.RemainCount), 0)
            //         & Filter.Gt(nameof(PromotionSession.SessionEndTime), DateTime.Now);
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallId),
                                Filter.In(x => x.PromotionID,promotionIdList),
                                Filter.Eq(x => x.IsDel,false)                            
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 减少场次库存
        public async Task<PromotionSession> ModifyRemaindCountInc(long sessionID,int count,bool isCycleSession = false)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, sessionID),
                                Filter.Gte(x => x.RemainCount,count)
                ) ;
            var update = Update.Inc(x => x.RemainCount,-count);
            if (isCycleSession)
            {
                update = update.Inc(x => x.UseCount, count);
            }
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 获取场次信息
        /// <summary>
        /// 获取场次信息
        /// </summary>
        /// <param name="sessionID">场次ID</param>
        /// <returns></returns>
        public async Task<PromotionSession> GetSessionData(long sessionID)
        {
            var filter = Filter.Eq(x => x.ID, sessionID);
            var projection = Projection.Include(x => x.SessionStartTime)
                                       .Include(x => x.SessionEndTime);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 获取场次信息
        public async Task<List<PromotionSession>> GetSessionListByIdList(long mallID,List<long> idList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.ID, idList)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 获取场次列表
        /// <summary>
        /// 获取场次列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="activityIdList">活动ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetIFSSessionList(long mallID,List<long> activityIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.In(x => x.PromotionID,activityIdList),
                                Filter.Eq(x => x.IsDel,false)
                );
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 根据活动ID获取场次有有效场次剩余的数据
        public async Task<List<PromotionSession>> GetSessionListByActivityID(long mallId, long activityID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallId),
                                Filter.Eq(x => x.PromotionID, activityID),
                                Filter.Eq(x => x.IsDel, false),
                                Filter.Gt(x => x.RemainCount,0),
                                Filter.Gt(x => x.EnterStartTime,DateTime.Now)
                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 根据ID集合查询场次
        public async Task<List<PromotionSession>> GetSessionListByIDList(List<long> idList)
        {
            var filter = Filter.In(x => x.ID, idList);
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 根据场次日期查询场次数据
        public async Task<List<PromotionSession>> GetEffectiveSessionListBySessionDate(long mallId, long promotionId,DateTime sessionDate)
        {
            var filter = Filter.Eq(nameof(PromotionSession.MallID), mallId)
                       & Filter.Eq(nameof(PromotionSession.PromotionID), promotionId)
                       & Filter.Eq(nameof(PromotionSession.IsDel), false)
                       & Filter.Eq(x => x.SessionStartDate,sessionDate.Date)
                       & Filter.Gt(nameof(PromotionSession.SessionEndTime), DateTime.Now);
            return await base.GetListAsync(filter: filter);
        }
        #endregion

    }
}
