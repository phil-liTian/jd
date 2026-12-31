using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 分账比例配置表
    /// </summary>
    public class RebateConfigRepository : ShoppingMallBaseRepository_Mongo<RebateConfig, long>
    {
        /// <summary>
        /// 根据商户ID列表，获取所有的配置
        /// </summary>
        /// <param name="shopIDs"></param>
        /// <returns></returns>
        public IEnumerable<RebateConfig> GetByShopIDs(long mallID,List<long> shopIDs)
        {
            return base.GetList(x =>x.MallID==mallID && shopIDs.Contains(x.ShopID));
        }
    }
}
