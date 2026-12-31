using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动报名统计
    /// </summary>
    public class ActivitySignStatisticsRepo : MallSPBaseRepository_Mongo<ActivitySignStatistics, long>
    {
        #region 查询活动下用户所有场次报名信息
        /// <summary>
        /// 查询活动下用户报名信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<List<ActivitySignStatistics>> GetList(long mallID, long promotionID, long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.StatisticsType, 2)
                );

            return await base.GetListAsync(filter: filter);
        }
        #endregion

        /// <summary>
        /// 查询活动下场次下用户报名信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<ActivitySignStatistics> GetStaticEntity(long mallID, long promotionID, long sessionID, long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.SessionID, sessionID),
                                Filter.Eq(x => x.StatisticsType, 2)
                );

            return await base.GetAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        #region 查询活动下用户总的报名次数
        /// <summary>
        /// 查询活动下用户总的报名次数
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<List<ActivitySignStatistics>> GetSignStatistics(long mallID, long promotionID, long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.StatisticsType, 1)
                );

            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 查主表
        /// <summary>
        /// 查询活动下用户总的报名次数
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<List<ActivitySignStatistics>> GetBasicSignStatistics(long mallID, long promotionID, long userID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.StatisticsType, 1)
                );

            return await base.GetListAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 根据ID修改次数
        /// <summary>
        /// 根据ID修改数据
        /// </summary>
        /// <param name="staticID"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<ActivitySignStatistics> UpdateSignCount(long staticID, int count, int limitCount = -1)
        {
            var filter = Filter.Eq(x => x.ID, staticID);
            if (limitCount > -1)
            {
                filter = Filter.And(filter, Filter.Lte(x => x.Count, limitCount));
            }
            var update = Update.Inc(x => x.Count, count);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 根据商场ID活动ID，场次ID 退还库存
        /// <summary>
        /// 根据商场ID活动ID，场次ID 退还库存
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="count">退还库存数量</param>
        /// <param name="sessionID">场次ID</param>
        /// <returns></returns>
        public async Task ReturnStatisticStock(long mallID, long promotionID, long userID, long sessionID = 0, int count = -1)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionID),
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Gte(x => x.Count, -count)
                );
            if (sessionID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(x => x.SessionID, sessionID));
            }
            var update = Update.Inc(x => x.Count, count);

            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion


    }
}
