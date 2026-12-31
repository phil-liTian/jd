using Mc.Incentive.Repository.Mongo;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.MP.Repository
{
    /// <summary>
    /// 商户信息-异步仓储
    /// </summary>
    public class ShopRepositoryReaderAsync : MallSPBaseRepository_Mongo<Shop, long>
    {
        #region 通过商场ID查询商场下所有的商户信息

        /// <summary>
        /// 通过商场ID查询商场下所有的商户信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<List<Shop>> GetList(long mallID)
        {
            return this.GetListAsync(p => p.MallID == mallID && p.Status == Mall.Enum.Status.Normal, limit: 5000);
        }

        #endregion

        #region 获取指定商户ID集合下状态正常的商户信息
        /// <summary>
        /// 获取指定商户ID集合下状态正常的商户信息
        /// </summary>
        /// <param name="ids">商户ID集合</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetListByIDsAndNormal(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.Status == Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);

            return await GetListAsync(filter, projection);
        }
        #endregion
    }
}
