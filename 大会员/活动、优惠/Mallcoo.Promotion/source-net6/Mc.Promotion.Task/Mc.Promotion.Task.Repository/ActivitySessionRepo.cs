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
    /// 活动场次
    /// </summary>
    public class ActivitySessionRepo : MallSPBaseRepository_Mongo<PromotionSession, long>
    {
        #region 根据ID集合查询
        /// <summary>
        /// 根据ID集合查询
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<PromotionSession>> GetListByIds(List<long> ids)
        {
            var filter = Filter.In(x => x.ID, ids);
            return await base.GetListAsync(filter);
        }
        #endregion
    }
}
