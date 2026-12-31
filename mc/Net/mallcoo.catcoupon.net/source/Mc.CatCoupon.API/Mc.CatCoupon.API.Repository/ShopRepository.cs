using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using Mc.Mall.Entity;

namespace Mc.CatCoupon.API.Repository
{
    /// <summary>
    /// 商户信息-异步仓储
    /// </summary>
    [DependencyIoc(typeof(ShopRepositoryReaderAsync))]
    public class ShopRepositoryReaderAsync : MallBaseRepositoryAsync_Mongo<Shop, long>
    {
        #region 查询商户信息

        /// <summary>
        /// 查询商户信息
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Task<Shop> Get(long shopID)
        {
            var filter = Filter.And(Filter.Eq(nameof(Shop.ID), shopID)) & Filter.Eq(nameof(Shop.Status), Mc.Mall.Enum.Status.Normal);
            return this.GetAsync(filter);
        }

        #endregion
    }
}
