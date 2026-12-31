using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.Config
{
    /// <summary>
    /// 
    /// </summary>
    public class ShopShowConfigRepository : ShoppingMallBaseRepository_Mongo<ShopShowConfig, long>
    {
        /// <summary>
        /// 批量根据商户ID获取其对应的展示配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIDs">商户ID集合</param>
        /// <returns></returns>
        public List<ShopShowConfig> GetListByShopIDs(long mallID, IEnumerable<long> shopIDs)
        {
            var filter = Filter.Where(x => x.MallID == mallID && shopIDs.Contains(x.ShopID));
            var projection = Projection.Include(x => x.MallID).Include(x => x.ShopID)
                .Include(x => x.IsShowOnShopList).Include(x => x.ShowOnShopListSortNum);

            return GetList(filter, projection);
        }
    }
}
