using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 活动消息推送记录
    /// </summary>
    public class ActivityPushRecordRepo : MallSPBaseRepository_Mongo<Mall.Entity.ActivityPushRecord, long>
    {
        #region 查询是否推送过
        /// <summary>
        /// 查询是否推送过
        /// </summary>
        /// <param name="promotionID">活动ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long promotionID, long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionRefID, promotionID),
                                Filter.Eq(x => x.MallID, mallID)
                );
            return await base.ExistsAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        #endregion
    }
}
