using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 订单日志
    /// </summary>
    public class PromotionOrderLogRepo : MallSPBaseRepository_Mongo<PromotionOrderLog, string>
    {
        #region 根据订单ID查询订单日志记录
        /// <summary>
        /// 根据订单ID查询订单日志记录
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="activityID">活动ID</param>
        /// <param name="orderNo">订单编号</param>
        /// <returns></returns>
        public async Task<List<PromotionOrderLog>> GetOrderLogList(long userID, long activityID, string orderNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.PromotionID, activityID),
                                Filter.Eq(x => x.OrderNo, orderNo),
                                Filter.Eq(x => x.UserID, userID)
                );
            return await base.GetListAsync(filter: filter, sort: Sort.Ascending(x => x.ID));
        }

        #endregion
    }
}
