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
    /// 商户配置-异步仓储
    /// </summary>
    public class ShopConfigRepositoryAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.ShopConfig, long>
    {
        #region 获取对应口令的核销商户
        /// <summary>
        /// 获取对应口令的核销商户
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="password">核销口令</param>
        /// <returns></returns>
        public async Task<ShopConfig> GetForPasswordUse(long mallID, string password)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.PasswordForVerify == password && x.Status != Mall.Enum.Status.Deleted);
            var projection = Projection.Include(x => x.ID).Include(x => x.ShopID).Include(x => x.PasswordForVerify);
            return await GetAsync(filter, projection);
        }
        #endregion
    }
}
