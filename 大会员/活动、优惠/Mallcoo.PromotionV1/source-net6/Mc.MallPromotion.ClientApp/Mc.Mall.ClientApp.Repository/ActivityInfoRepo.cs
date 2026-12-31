using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动内容 --标签
    /// </summary>
    public class ActivityInfoRepo : MallSPBaseRepository_Mongo<ActivityInfo, long>
    {
        #region 根据活动ID集合查询
        /// <summary>
        /// 根据活动ID集合查询
        /// </summary>
        /// <param name="actIdList"></param>
        /// <returns></returns>
        public async Task<List<ActivityInfo>> GetListByActList(List<long> actIdList)
        {
            var filter = Filter.In(x => x.ActID,actIdList);
            return await base.GetListAsync(filter);
        }
        #endregion

        #region 根据活动ID查询
        /// <summary>
        /// 根据活动ID查询
        /// </summary>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task<ActivityInfo> GetByActID(long actID)
        {
            var filter = Filter.Eq(x => x.ActID,actID);
            return await base.GetAsync(filter); 
        }
        #endregion

    }
}
