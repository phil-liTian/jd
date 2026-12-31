using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 活动商场限制
    /// </summary>
    public class MallActivityLimitRepo : MallSPBaseRepository_Mongo<MallActivityLimit, long>
    {
        #region 查询数据
        /// <summary>
        /// 是否有数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsExists()
        {
            var filter = Filter.Empty;
            return await base.ExistsAsync(filter);
        }
        #endregion

        #region 查询数据
        public async Task<MallActivityLimit> GetOne()
        {
            var filter = Filter.Empty;
            return await base.GetAsync(filter);
        }
        #endregion

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="mallActivityLimit"></param>
        /// <returns></returns>
        public async Task ModifyData(MallActivityLimit mallActivityLimit)
        {
            var filter = Filter.Eq(x => x.ID, mallActivityLimit.ID);
            var update = Update.Set(x => x.MallIDList, mallActivityLimit.MallIDList)
                               .Set(x => x.UpdateID, mallActivityLimit.UpdateID)
                               .Set(x => x.UpdateTime, DateTime.Now);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

    }
}
