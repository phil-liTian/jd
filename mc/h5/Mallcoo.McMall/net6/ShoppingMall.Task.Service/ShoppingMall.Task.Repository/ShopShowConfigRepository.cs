using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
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
                .Include(x => x.MallID).Include(x => x.ShopID).Include(x => x.ShopName)
                .Include(x => x.IsConsume);

            return Get(filter, projection);
        }

        public List<ShopShowConfig> GetListByShopIds(long mallId, List<long> shopIds)
        {
            var filter = Filter.Where(x => shopIds.Contains(x.ShopID) && x.MallID == mallId);
            var project = Projection.Include(x => x.ShopID).Include(x => x.ShopName);
            return GetList(filter: filter, projection: project, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetPageList(int pageIndex, int pageSize)
        {
            var filter = Filter.Where(o => o.MallID > 1 && o.ShopID != RepositoryConfig.VirtulShopID);
            var sort = Sort.Ascending(x => x.ID);
            var project = Projection.Exclude(x => x.Updater).Exclude(x => x.UpdaterID).Exclude(x => x.UpdaterTime)
                .Exclude(x => x.CreatorID).Exclude(x => x.CreatorTime).Exclude(x => x.Creator);
            return GetList(filter: filter, projection: project, sort: sort, skip: (pageIndex - 1) * pageSize, limit: pageSize);
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetListByShopIds(List<long> shopIds)
        {
            var filter = Filter.Where(x => shopIds.Contains(x.ShopID));
            var project = Projection.Include(x => x.ShopID).Include(x => x.ShopName);
            return GetList(filter: filter, projection: project);
        }
    }
}
