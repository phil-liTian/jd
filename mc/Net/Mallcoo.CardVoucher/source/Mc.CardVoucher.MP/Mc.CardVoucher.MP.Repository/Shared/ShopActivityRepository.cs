using Mc.CardVoucher.Repository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository.Shared
{
    /// <summary>
    /// 商户与活动表-异步仓储
    /// </summary>
    public class ShopActivityRepositoryAsync : MallBaseRepositoryAsync_Mongo<ShopActivity, string>
    {
        #region 更新业务数据

        /// <summary>
        /// 更新业务数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task UpdateBusinessData(ShopActivity entity)
        {
            var filter = Filter.And(
                 Filter.Eq(nameof(ShopActivity.MallID), entity.MallID),
                 Filter.Eq(nameof(ShopActivity.ActivityID), entity.ActivityID));
            var update = Update.Set(nameof(ShopActivity.StartTime), entity.StartTime)
                .Set(nameof(ShopActivity.EndTime), entity.EndTime)
                .Set(nameof(ShopActivity.Status), entity.Status);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion
    }
}
