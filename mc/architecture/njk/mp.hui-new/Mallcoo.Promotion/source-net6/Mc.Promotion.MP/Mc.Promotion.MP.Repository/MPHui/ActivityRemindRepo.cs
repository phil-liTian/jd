using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 消息提醒
    /// </summary>
    public class ActivityRemindRepo : MallSPBaseRepository_Mongo<ActivityRemind, long>
    {
        #region 修改报名提醒数据
        /// <summary>
        /// 修改报名提醒数据预计推送时间
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="activityID">活动ID</param>
        /// <param name="estimateTime">推送时间</param>
        /// <returns></returns>
        public async Task ModifySignRemind(long mallId, long activityID, DateTime estimateTime)
        {
            var filer = Filter.And(
                               Filter.Eq(x => x.MallID, mallId),
                               Filter.Eq(x => x.ActivityID, activityID),
                               Filter.Eq(x => x.IsTimely, false),
                               Filter.Eq(x => x.IsExcuteComplete, false),
                               Filter.Eq(x => x.Status, Mc.Mall.Enum.PromotionTaskStatus.Queue),
                               Filter.Eq(x => x.RemindType, 1)
                );
            var update = Update.Set(x => x.EstimateTime, estimateTime);
            await base.UpdateManyAsync(filter: filer, update: update);
        }
        #endregion
    }
}
