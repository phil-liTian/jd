using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 活动报名统计
    /// </summary>
    public class ActivitySignStatisticsRepo : MallSPBaseRepository_Mongo<Mall.Entity.ActivitySignStatistics, long>
    {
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
