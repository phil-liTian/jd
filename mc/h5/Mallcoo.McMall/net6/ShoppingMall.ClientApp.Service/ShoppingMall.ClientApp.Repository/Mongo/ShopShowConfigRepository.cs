using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 商户展示配置 仓储
    /// </summary>
    public class ShopShowConfigRepository : ShoppingMallBaseRepository_Mongo<ShopShowConfig, long>
    {
        #region 获取商场下商户的展示配置集合
        /// <summary>
        /// 获取商场下商户的展示配置集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public List<ShopShowConfig> GetListByMallID(long mallID, string shopName, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, shopName);

            var projection = Projection
                .Include(x => x.MallID).Include(x => x.ShopID).Include(x => x.ShopName)
                .Include(x => x.IsShowOnShopList).Include(x => x.ShowOnShopListSortNum);
            //var sort = Sort.Descending(x => x.ShowOnShopListSortNum);
            var sort = Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
                Sort.Descending(x => x.ShowOnShopListSortNum),
                Sort.Descending(x => x.CreatorTime)
            });
            int skipCount = (pageIndex - 1) * pageSize;



            return GetList(filter, projection, sort: sort, limit: pageSize, skip: skipCount);
        }


        /// <summary>
        /// 获取商场下商户的展示配置集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public ShopShowConfig GetShopConfigByShopID(long mallID, long shopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID);

            var projection = Projection
                .Include(x => x.MallID).Include(x => x.ShopID)
                .Include(x => x.IsConsume);

            return Get(filter, projection);
        }

        /// <summary>
        /// 根据商户ID获取其对应的配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public ShopShowConfig GetSettingByShopID(long mallID, long shopID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID);
            var projection = Projection.Include(x => x.ShopID).Include(x => x.ShopName)
                .Include(x => x.IsConsume).Include(x => x.CanApproveReturn).Include(x => x.IsMallShop);

            return Get(filter, projection);
        }

        /// <summary>
        /// 获取商场下商户的展示配置集合的数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <returns></returns>
        public long GetCountByMallID(long mallID, string shopName)
        {
            var filter = GetListFilter(mallID, shopName);
            return Count(filter);
        }

        /// <summary>
        /// 获取商场下商户的展示配置集合 查询条件
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <returns></returns>
        private FilterDefinition<ShopShowConfig> GetListFilter(long mallID, string shopName)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.IsShowOnShopList && x.ShopID != RepositoryConfig.VirtulShopID);//去除公共商品库商品

            #region 商户名搜索
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                shopName = shopName.Trim().ToLower();
                filter = Filter.And(filter, Filter.Where(x => x.SearchShopName.Contains(shopName) || x.SearchShopAlias.Contains(shopName)));
            }
            #endregion

            return filter;
        }
        #endregion


        #region 获取商场下所有禁用的商户 

        /// <summary>
        /// 获取商户下禁用的商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public IEnumerable<long> GetForbiddenShopIdByMallId(long mallId)
        {
            var list = this.GetList(Filter.Where(o => o.MallID == mallId && !o.IsShowOnShopList), projection: Projection.Include(o => o.ShopID));
            return list.Select(o => o.ShopID).ToList();
        }
        /// <summary>
        /// 获取禁用的商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<long> GetForbiddenShopId(long mallId, List<long> shopIds)
        {
            var list = this.GetList(Filter.Where(o => o.MallID == mallId && !o.IsShowOnShopList && shopIds.Contains(o.ShopID)), projection: Projection.Include(o => o.ShopID));
            return list.Select(o => o.ShopID).ToList();
        }

        /// <summary>
        /// 获取禁用的商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<long> GetForbiddenShopId(List<long> mallIds, List<long> shopIds)
        {
            var list = this.GetList(Filter.Where(o => mallIds.Contains(o.MallID) && !o.IsShowOnShopList && shopIds.Contains(o.ShopID)), projection: Projection.Include(o => o.ShopID));
            return list.Select(o => o.ShopID).ToList();
        }
        #endregion

        /// <summary>
        /// 根据商户Id集合获取商品ShowConfig
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetShopList(long mallId)
        {
            var filter = Filter.Where(x => x.MallID == mallId);
            var project = Projection.Include(x => x.MallID).Include(x => x.MallName)
                .Include(x => x.ShopID).Include(x => x.ShopName);

            return GetList(filter: filter, projection: project);
        }


        /// <summary>
        /// 商户搜索
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="keyword"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<ShopShowConfig> Search(long mallId, string keyword, int count)
        {
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();
            }
            var filter = Filter.Where(x => x.MallID == mallId && (x.SearchShopName.Contains(keyword) || x.SearchShopAlias.Contains(keyword)) && x.IsShowOnShopList);
            var project = Projection.Include(x => x.MallID).Include(x => x.MallName)
                .Include(x => x.ShopID).Include(x => x.ShopName).Include(x => x.ShopLogo).Include(x => x.ShopAlias);
            var sort = Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
            Sort.Descending(t=>t.ShowOnShopListSortNum),
            Sort.Descending(t=>t.CreatorTime)
            });
            return GetList(filter: filter, projection: project, sort: sort, limit: count);

        }

        /// <summary>
        /// 通过shopId获取商户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<ShopShowConfig> Search(long mallID, List<long> shopIds)
        {

            var filter = Filter.Where(x => x.MallID == mallID && x.IsShowOnShopList);
            filter = Filter.And(filter, Filter.Where(x => shopIds.Contains(x.ShopID)));
            var project = Projection.Include(x => x.MallID).Include(x => x.MallName)
                .Include(x => x.ShopID).Include(x => x.ShopName).Include(x => x.ShopLogo).Include(x => x.ShopAlias)
                .Include(x => x.FloorList).Include(x => x.SubCommercialTypeName);
            var sort = Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
            Sort.Descending(t=>t.ShowOnShopListSortNum),
            Sort.Descending(t=>t.CreatorTime)
            });
            return GetList(filter: filter, projection: project, sort: sort);
        }
    }
}
