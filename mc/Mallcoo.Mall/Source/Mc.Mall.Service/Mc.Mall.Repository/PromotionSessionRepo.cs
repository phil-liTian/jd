using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 场次
    /// </summary>
    public class PromotionSessionRepo : MallSPBaseRepository_Mongo<PromotionSession, long>
    {
        #region 修改剩余库存数据
        /// <summary>
        /// 修改剩余库存
        /// </summary>
        /// <param name="id">场次ID</param>
        /// <param name="storeCount">次数</param>
        /// <returns></returns>
        public async Task ModifySessionStore(long id,int storeCount)
        {
            var filter = Filter.Eq(nameof(PromotionSession.ID), id);
            if (storeCount < 0)
            {
                filter = filter & Filter.Gte(nameof(PromotionSession.RemainCount), (0 - storeCount));
            }
            var update = Update.Inc(nameof(PromotionSession.RemainCount), storeCount);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion
    }
}
