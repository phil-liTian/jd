using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Repository
{
    /// <summary>
    /// 活动场次
    /// </summary>
    public class ActivitySessionRepo : MallSPBaseRepository_Mongo<PromotionSession, long>
    {
        #region 查询活动下所有场次数据
        /// <summary>
        /// 查询商场活动下所有场次数据
        /// </summary>
        /// <param name="actID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetActivitySessionList(long actID,long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.IsDel,false)
                );
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 删除场次
        /// <summary>
        /// 删除场次数据
        /// </summary>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        public async Task<PromotionSession> DelSession(long sessionID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, sessionID),
                                Filter.Eq(x => x.IsDel, false)
                );
            var update = Update.Set(x => x.IsDel,true);

            return await base.FindOneAndUpdateAsync(filter,update);
        }
        #endregion
        #region 回滚删除场次
        /// <summary>
        /// 回滚删除场次
        /// </summary>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        public async Task<PromotionSession> ResetDelSession(long sessionID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, sessionID),
                                Filter.Eq(x => x.IsDel, true)
                );
            var update = Update.Set(x => x.IsDel, false);

            return await base.FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 修改场次库存
        /// <summary>
        /// 修改场次库存
        /// </summary>
        /// <param name="sessionID">场次</param>
        /// <param name="quantity">数量</param>
        /// <returns></returns>
        public async Task<PromotionSession> ModifySessionQuantity(long sessionID,int quantity)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, sessionID),
                                Filter.Eq(x => x.IsDel, false)
                );
            if(quantity < 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.RemainCount, Math.Abs(quantity))
                    );
            }
            var update = Update.Inc(x => x.RemainCount, quantity)
                               .Inc(x => x.TotalCount, quantity);
            return await base.FindOneAndUpdateAsync(filter:filter,update:update);
        }
        #endregion

        #region 删除活动下所有场次
        /// <summary>
        /// 删除活动下所有场次
        /// </summary>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task DelAllSession(long actID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, actID),
                                Filter.Eq(x => x.IsDel, false)
                );
            var update = Update.Set(x => x.IsDel, true);

            await base.UpdateManyAsync(filter, update);
        }
        #endregion

        #region 修改场次信息
        /// <summary>
        /// 修改场次信息
        /// </summary>
        /// <param name="sessiongID">场次ID</param>
        /// <param name="startDate">场次开始日期</param>
        /// <param name="endDate">场次结束日期</param>
        /// <param name="startTime">场次开始时间</param>
        /// <param name="endTime">场次结束时间</param>
        /// <param name="enterStartTime">入场开始时间</param>
        /// <param name="enterEndTime">入场结束时间</param>
        /// <returns></returns>
        public async Task UpdateSession(long sessiongID, DateTime startDate, DateTime endDate, DateTime startTime,DateTime endTime,DateTime enterStartTime,DateTime enterEndTime)
        {
            var filter = Filter.Eq(x => x.ID,sessiongID);
            var update = Update.Set(x => x.SessionStartDate, startDate)
                              .Set(x => x.SessionEndDate, endDate)
                              .Set(x => x.SessionStartTime, startTime)
                              .Set(x => x.SessionEndTime, endTime)
                              .Set(x => x.EnterStartTime, enterStartTime)
                              .Set(x => x.EnterEndTime, enterEndTime);
            await base.UpdateOneAsync(filter, update);
        }
        #endregion

        public async Task<List<PromotionSession>> DelSessionList(List<long> sessionIdList)
        {
            var filter = Filter.In(x => x.ID, sessionIdList);
            return await base.GetListAsync(filter);
        }

    }
}
