using Mc.Mall.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Enum;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 商户信息-异步仓储
    /// </summary>
    public class ShopRepositoryReaderAsync : SPMallBaseRepositoryAsync_Mongo<Shop, long>
    {
        #region 查询商户信息【返回部分字段】

        /// <summary>
        /// 查询商户信息【返回部分字段】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopCode">商户编号</param>
        /// <returns></returns>
        public Task<Shop> Get(long mallID, string shopCode)
        {
            var filter = Filter.And(
                    Filter.Eq(nameof(Shop.MallID), mallID),
                    Filter.Eq(nameof(Shop.ShopCode), shopCode)
                    ,Filter.Eq(nameof(Shop.Status), Status.Normal));

            var projection = Projection
                    .Include(nameof(Shop.ID))
                    .Include(nameof(Shop.Name))
                    .Include(nameof(Shop.MallID))
                    .Include(nameof(Shop.ShopCode));

            return this.GetAsync(filter, projection);
        }

        #endregion

        #region 查询商户信息【返回部分字段】

        /// <summary>
        /// 查询商户信息【返回部分字段】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Task<Shop> Get(long mallID, long shopID)
        {
            var filter = Filter.And(
                    Filter.Eq(nameof(Shop.MallID), mallID),
                    Filter.Eq(nameof(Shop.ID), shopID)
                    ,Filter.Eq(nameof(Shop.Status),Status.Normal));

            var projection = Projection
                    .Include(nameof(Shop.ID))
                    .Include(nameof(Shop.Name))
                    .Include(nameof(Shop.MallID))
                    .Include(nameof(Shop.ShopCode));
            return this.GetAsync(filter, projection);
        }

        #endregion
    }
}
