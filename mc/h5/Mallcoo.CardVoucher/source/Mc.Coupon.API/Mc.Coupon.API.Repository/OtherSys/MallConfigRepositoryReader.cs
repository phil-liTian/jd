using Mc.CardVoucher.Repository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 商场配置表-异步仓储
    /// </summary>
    public class MallConfigRepositoryReaderAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.MallConfig, long>
    {
        #region 获取商场口令核销配置【口令核销接口专用】
        /// <summary>
        /// 获取商场口令核销配置【口令核销接口专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<MallConfig> GetForPasswordUse(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var projection = Projection.Include(x => x.ID).Include(x => x.PasswordForVerify);
            return await GetAsync(filter, projection);
        }
        #endregion
    }
}
