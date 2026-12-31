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
    /// 用户使用报名次数限制周期性限制
    /// </summary>
    public class ActCycleLimitUseRecordRepo : MallSPBaseRepository_Mongo<ActCycleLimitUseRecord, long>
    {
        #region 查询用户订单是否存在这样的数据
        /// <summary>
        /// 查询用户订单是否存在这样的数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<ActCycleLimitUseRecord> GetUserUseRecord(long mallID, long userID, string orderNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderNo, orderNo),
                                Filter.Eq(x => x.UserID, userID),
                                Filter.Eq(x => x.MallID, mallID)
                );
            return await base.GetAsync(filter);
        }
        #endregion
    }
}
