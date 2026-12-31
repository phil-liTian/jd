using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 消息通知时间修改
    /// </summary>
    public class ActivityNoticeRepo : MallSPBaseRepository_Mongo<ActivityNotice, long>
    {
        #region 查询商场推送时间是否已经修改
        /// <summary>
        /// 查询商场当天推送时间是否已经修改
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="executeTimeDay">天数戳</param>
        /// <returns></returns>
        public async Task<ActivityNotice> GetNotice(long mallID, long executeTimeDay)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ExecuteTimeDay, executeTimeDay)
                );
            var update = Update.Set(x => x.Desc, "");
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="activityNotice"></param>
        /// <returns></returns>
        public async Task ModifyNotice(ActivityNotice activityNotice)
        {
            #region 修改
            if (activityNotice.ID > 0)
            {
                var filter = Filter.Eq(x => x.ID, activityNotice.ID);
                var update = Update.Set(x => x.SendTimeType, activityNotice.SendTimeType)
                                   .Set(x => x.PreDays, activityNotice.PreDays)
                                   .Set(x => x.PreTime, activityNotice.PreTime)
                                   .Set(x => x.PreHours, activityNotice.PreHours);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
            #endregion
            #region 新增
            else
            {
                await base.InsertAsync(activityNotice);
            }
            #endregion
        }
    }
}
