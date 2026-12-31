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
    /// 商户团购表--异步仓储
    /// </summary>
    public class ShopGrouponRepositoryAsync : MallBaseRepositoryAsync_Mongo<ShopGroupon, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(ShopGroupon);

        #endregion

        #region 更新业务数据

        /// <summary>
        /// 更新业务数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task UpdateBusinessData(ShopGroupon entity)
        {
           var filter = Filter.And(
                Filter.Eq(nameof(ShopGroupon.MallID), entity.MallID),
                Filter.Eq(nameof(ShopGroupon.GrouponID), entity.GrouponID));
            var update = Update.Set(nameof(ShopGroupon.StartTime), entity.StartTime)
                .Set(nameof(ShopGroupon.EndTime), entity.EndTime)
                .Set(nameof(ShopGroupon.Status), entity.Status);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion
    }
}
