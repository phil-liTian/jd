using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Repository.Record
{
    /// <summary>
    /// 用户额外参与机会表 异步仓储
    /// </summary>
    public class ExtraChanceInfoRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<ExtraChanceInfo, long>
    {
        #region 用户信息补全

        #region 获取一批用户额外参与机会，用于用户信息补全
        /// <summary>
        /// 获取一批用户额外参与机会，用于用户信息补全
        /// </summary>
        /// <param name="maxID">上一批次最大ID</param>
        /// <param name="limit">每批次获取的数据量</param>
        /// <returns></returns>
        public async Task<List<ExtraChanceInfo>> GetListByUserCompletion(long maxID, int limit)
        {
            var filter = Filter.Where(x => x.ID > maxID);
            var projection = Projection.Include(x => x.ID)
                .Include(x => x.MallID)
                .Include(x => x.UserID)
                .Include(x => x.Mobile);
            var sort = Sort.Ascending(x => x.ID);

            return await GetListAsync(filter, projection, sort, limit);
        }
        #endregion

        #region 补全缺失的用户信息
        /// <summary>
        /// 补全缺失的用户信息
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="mobile">用户手机号</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateUserInfo(long id, string mobile)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Mobile, mobile);

            await UpdateOneAsync(filter, update);
        }
        #endregion

        #endregion
    }
}
