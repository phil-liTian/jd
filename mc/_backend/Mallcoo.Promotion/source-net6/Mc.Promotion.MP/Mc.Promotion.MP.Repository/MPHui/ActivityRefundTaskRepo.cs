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
    /// 退款任务
    /// </summary>
    public class ActivityRefundTaskRepo : MallSPBaseRepository_Mongo<ActivityRefundTask, long>
    {
        #region 查询任务
        public async Task<ActivityRefundTask> GetTaskData(long orderID, long activityID, long sessionID, long signID, long userID, string refundTaskNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.RefundTaskNo, refundTaskNo),
                                Filter.Eq(x => x.SessionID, sessionID),
                                Filter.Eq(x => x.SignID, signID),
                                Filter.Eq(x => x.OrderID, orderID),
                                Filter.Eq(x => x.PromotionID, activityID)
                );
            var sort = Sort.Descending(x => x.ID);
            return await base.GetAsync(filter: filter, sort: sort);
        }
        #endregion
    }
}
