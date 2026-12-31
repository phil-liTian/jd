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
    /// 商户优惠表-异步仓储
    /// </summary>
    public class ShopPromotionRepositoryAsync : MallBaseRepositoryAsync_Mongo<ShopPromotion, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(ShopPromotion);

        #endregion

        #region 更新业务数据

        /// <summary>
        /// 更新业务数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task UpdateBusinessData(ShopPromotion entity)
        {
           var filter = Filter.And(
                Filter.Eq(nameof(ShopPromotion.MallID), entity.MallID),
                Filter.Eq(nameof(ShopPromotion.PromotionID), entity.PromotionID));
            var update = Update.Set(nameof(ShopPromotion.StartTime), entity.StartTime)
                .Set(nameof(ShopPromotion.EndTime), entity.EndTime)
                .Set(nameof(ShopPromotion.Status), entity.Status);
            return this.FindOneAndUpdateAsync(filter, update);
        } 

        #endregion
    }
}
