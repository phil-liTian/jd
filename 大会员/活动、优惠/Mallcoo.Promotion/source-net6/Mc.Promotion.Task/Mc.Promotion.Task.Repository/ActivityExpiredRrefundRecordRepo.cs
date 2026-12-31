using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 执行记录
    /// </summary>
    public class ActivityExpiredRrefundRecordRepo : MallSPBaseRepository_Mongo<ActivityExpiredRrefundRecord, string>
    {
        #region 查询是否存在任务
        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public ActivityExpiredRrefundRecord GetByOrderID(long mallID, long orderID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID, orderID),
                                Filter.Eq(x => x.MallID, mallID)
                );
            return base.Get(filter: filter);
        }
        #endregion
    }
}
