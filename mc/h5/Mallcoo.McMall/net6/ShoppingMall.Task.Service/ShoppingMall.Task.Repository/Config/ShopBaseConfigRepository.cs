using MongoDB.Driver;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Config
{
    public class ShopBaseConfigRepository : ShoppingMallBaseRepository_Mongo<ShopBaseConfig, long>
    {
        public IEnumerable<ShopBaseConfig> GetListByShopIds(IEnumerable<long> shopIds) {
            return GetList(o => shopIds.Contains(o.ShopID) && o.IsOpenMgMessage);
        }
    }
}
