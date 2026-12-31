using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 查询支付结果
    /// </summary>
    public class ActNotifyTaskRepo : MallSPBaseRepository_Mongo<Mall.Entity.ActNotifyTask, long>
    {
        #region 查询任务是否存在
        /// <summary>
        /// 查询任务是否存在
        /// </summary>
        /// <param name="actNotifyTask"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(ActNotifyTask actNotifyTask)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderNo, actNotifyTask.OrderNo),
                                Filter.Eq(x => x.PayCenterOrderID, actNotifyTask.PayCenterOrderID),
                                Filter.Eq(x => x.NotifyType, actNotifyTask.NotifyType)
                );
            return await base.ExistsAsync(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion
    }
}
