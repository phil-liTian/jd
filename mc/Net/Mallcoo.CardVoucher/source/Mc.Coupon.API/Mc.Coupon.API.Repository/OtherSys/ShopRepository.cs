using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 商户信息-异步仓储
    /// </summary>
    public class ShopRepositoryReaderAsync : MallBaseRepositoryAsync_Mongo<Shop, long>
    {
        #region 根据商户ID集合获取其对应的包含业态的商户基本信息
        /// <summary>
        /// 根据商户ID集合获取其对应的包含业态的商户基本信息
        /// </summary>
        /// <param name="shopIDs">商户ID集合</param>
        /// <returns></returns>
        public Task<List<Shop>> GetListCommercialType(IEnumerable<long> shopIDs)
        {
            var filter = Filter.Where(x => shopIDs.Contains(x.ID) && x.Status == Status.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Logo).Include(x => x.CommercialTypeID)
                .Include(x => x.CommercialTypeName);

            return this.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 更新是否存在团购

        /// <summary>
        /// 更新是否存在团购
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="idList">商户ID集合</param>
        /// <param name="hasActivity">是否有团购</param>
        /// <returns></returns>
        public System.Threading.Tasks.Task UpdateHasGroupon(long mallID, List<long> idList, bool hasGroupon)
        {
            var filter = Filter.Empty;
            if (hasGroupon)
            {
                filter = Filter.In(nameof(Mc.CardVoucher.Entity.Util._id), idList);
            }
            else
            {
                filter = Filter.And(Filter.Eq(nameof(Shop.MallID), mallID), Filter.Nin(nameof(Mc.CardVoucher.Entity.Util._id), idList));
            }
            var update = Update.Set(nameof(Shop.HasGroupon), hasGroupon);
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region 更新是否存在活动

        /// <summary>
        /// 更新是否存在活动
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="idList">商户ID集合</param>
        /// <param name="hasActivity">是否有活动</param>
        /// <returns></returns>
        public Task UpdateHasActivity(long mallID, List<long> idList, bool hasActivity)
        {
            var filter = Filter.Empty;
            if (hasActivity)
            {
                filter = Filter.In(nameof(Mc.CardVoucher.Entity.Util._id), idList);
            }
            else
            {
                filter = Filter.And(Filter.Eq(nameof(Shop.MallID), mallID), Filter.Nin(nameof(Mc.CardVoucher.Entity.Util._id), idList));
            }
            var update = Update.Set(nameof(Shop.HasActivity), hasActivity);
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region 更新是否存在优惠

        /// <summary>
        /// 更新是否存在优惠
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="idList">商户ID集合</param>
        /// <param name="hasPromotion">是否存在优惠</param>
        /// <returns></returns>
        public System.Threading.Tasks.Task UpdateHasPromotion(long mallID, List<long> idList, bool hasPromotion)
        {
            var filter = Filter.Empty;
            if (hasPromotion)
            {
                filter = Filter.In(nameof(Mc.CardVoucher.Entity.Util._id), idList);
            }
            else
            {
                filter = Filter.And(Filter.Eq(nameof(Shop.MallID), mallID), Filter.Nin(nameof(Mc.CardVoucher.Entity.Util._id), idList));
            }
            var update = Update.Set(nameof(Shop.HasPromotion), hasPromotion);
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region 获取商户基本信息
        /// <summary>
        /// 获取商户基本信息
        /// </summary>
        /// <param name="id">商户ID</param>
        /// <returns></returns>
        public async Task<Shop> GetByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);
            return await GetAsync(filter, projection);
        }
        #endregion

        #region 获取指定商户基础信息集合【核销商户信息专用】
        /// <summary>
        /// 获取指定商户基础信息集合【核销商户信息专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIds">商户ID</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetListForVerify(long mallID, IEnumerable<long> shopIds)
        {
            var filterShop = Filter.And(
                Filter.Eq(nameof(Shop.MallID), mallID),
                Filter.Eq(nameof(Shop.Status), Mall.Enum.Status.Normal),
                Filter.In(nameof(Shop.ID), shopIds));
            var projectShop = Projection
                .Include(nameof(Shop.ID))
                .Include(nameof(Shop.Name))
                .Include(nameof(Shop.Logo));

            return await GetListAsync(filterShop, projectShop);
        }
        #endregion
    }
}
