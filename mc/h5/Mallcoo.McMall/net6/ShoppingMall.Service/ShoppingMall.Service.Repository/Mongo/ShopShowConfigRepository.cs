using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class ShopShowConfigRepository : ShoppingMallBaseRepository_Mongo<ShopShowConfig, long>
    {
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
                .Include(x => x.IsConsume).Include(x => x.CanApproveReturn).Include(x => x.ContractNo)
                .Include(x => x.MallBrokerageScale);

            return Get(filter, projection);
        }

        /// <summary>
        /// 获取商场被禁用的商户（仅返回shopId）
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetMallBanShopIds(long mallId)
        {
            var filter = Filter.Where(x => x.MallID == mallId && !x.IsShowOnShopList);

            var project = Projection.Include(x => x.ShopID);

            return this.GetList(filter: filter, projection: project);

        }

        /// <summary>
        /// 获取商户列表分页
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetList(long mallId, string name, bool includeCommon)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.IsShowOnShopList);
            if (!string.IsNullOrWhiteSpace(name))
            {
                filter &= Filter.Where(x => x.ShopName.Contains(name));
            }
            if (!includeCommon)
            {
                filter &= Filter.Where(x => x.ShopID != RepositoryConfig.VirtulShopID);
            }
            var sort = Sort.Combine(new List<SortDefinition<ShopShowConfig>> {
                         Sort.Descending(t=>t.ShowOnShopListSortNum),
                        Sort.Descending(t=>t.CreatorTime) });
            var project = Projection.Exclude(x => x.Creator).Exclude(x => x.CreatorID).Exclude(x => x.CreatorTime)
                .Exclude(x => x.Updater).Exclude(x => x.UpdaterID).Exclude(x => x.UpdaterTime).Exclude(x => x.AutoUpdateTime);
            var list = GetList(filter: filter, projection: project, sort: sort);
            return list;
        }
    }
}
