using Mc.Mall.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Business;
using System.Text.RegularExpressions;
using MongoDB.Bson;

namespace Mc.CardVoucher.MP.Repository.Shared
{
    /// <summary>
    /// 商户信息-异步仓储
    /// </summary>
    public class ShopRepositoryReaderAsync : MallBaseRepositoryAsync_Mongo<Shop, long>
    {
        /// <summary>
        /// 根据ID集合获取正常状态的ID集合（用于剔除异常状态的商户）
        /// </summary>
        /// <param name="shopIDList"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetBaseListByIDsNormal(IEnumerable<long> shopIDList)
        {
            var filter = Filter.Where(x => shopIDList.Contains(x.ID) && x.Status == Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ID);

            return await GetListAsync(filter: filter, projection: projection);
        }

        #region 通过商户ID集合 获取其对应的商户名称
        /// <summary>
        /// 通过商户ID集合 获取其对应的商户名称
        /// </summary>
        /// <param name="shopIDList">商户ID集合</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetListByIDs(IEnumerable<long> shopIDList)
        {
            var filter = Filter.Where(x => shopIDList.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID)
                .Include(x => x.Name).Include(x => x.Logo).Include(x => x.Status);

            return await GetListAsync(filter: filter, projection: projection);
        }
        #endregion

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

        #region 获取商户名称

        /// <summary>
        /// 获取商户名称
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<string> GetByName(long shopID)
        {
            var shop = await this.GetAsync(p => p.ID == shopID, x => new { x.Name });
            return (shop == null ? null : shop.Name);
        }

        #endregion

        #region 通过IDList获取商户
        /// <summary>
        /// 通过ID获取商户
        /// </summary>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<long>> GetByIDList(List<long> IDList, long mid)
        {
            var filter = Filter.In(nameof(Shop.ID), IDList) & Filter.Eq(nameof(Shop.MallID), mid) & Filter.Eq(nameof(Shop.Status), Mc.Mall.Enum.Status.Normal);
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return list.Select(o => o.ID).ToList();
            }
            else
            {
                return new List<long>();
            }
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
                filter = Filter.In(nameof(Entity.Util._id), idList);
            }
            else
            {
                filter = Filter.And(Filter.Eq(nameof(Shop.MallID), mallID), Filter.Nin(nameof(Entity.Util._id), idList));
            }
            var update = Update.Set(nameof(Shop.HasPromotion), hasPromotion);
            return this.UpdateManyAsync(filter, update);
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
                filter = Filter.In(nameof(Entity.Util._id), idList);
            }
            else
            {
                filter = Filter.And(Filter.Eq(nameof(Shop.MallID), mallID), Filter.Nin(nameof(Entity.Util._id), idList));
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
                filter = Filter.In(nameof(Entity.Util._id), idList);
            }
            else
            {
                filter = Filter.And(Filter.Eq(nameof(Shop.MallID), mallID), Filter.Nin(nameof(Entity.Util._id), idList));
            }
            var update = Update.Set(nameof(Shop.HasActivity), hasActivity);
            return this.UpdateManyAsync(filter, update);
        }

        #endregion

        #region 通过商户编号查询商户信息

        /// <summary>
        /// 通过商户编号查询商户信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopCode">商户编号</param>
        /// <returns></returns>
        public Task<Shop> Get(long mallID, string shopCode)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(Shop.MallID), mallID),
                Filter.Eq(nameof(Shop.ShopCode), shopCode));
            return this.GetAsync(filter);
        }

        #endregion

        #region 查询商户信息

        /// <summary>
        /// 查询商户信息
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Task<Shop> Get(long shopID)
        {
            var filter = Filter.And(Filter.Eq(nameof(Shop.ID), shopID));
            return this.GetAsync(filter);
        }

        #endregion

        #region 商户名自动补全
        /// <summary>
        /// 商户名自动补全
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="name">商户名</param>
        /// <param name="pageSize">返回结果条数</param>
        /// <returns></returns>
        public async Task<List<Shop>> AutoComplete(long mallID, string name, int pageSize)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            if (!string.IsNullOrWhiteSpace(name))
            {
                Regex regexString = new Regex(StringBusiness.EscapeSpecialChars(name), RegexOptions.IgnoreCase);
                filter = Filter.And(filter, Filter.Regex(nameof(Shop.Name), new BsonRegularExpression(regexString)));
            }
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);

            return await GetListAsync(filter, projection, limit: pageSize);
        }
        #endregion 
    }
}
