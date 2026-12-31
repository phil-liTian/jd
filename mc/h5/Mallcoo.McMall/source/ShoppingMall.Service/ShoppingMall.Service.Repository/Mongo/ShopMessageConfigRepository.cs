using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class ShopMessageConfigRepository : ShoppingMallBaseRepository_Mongo<ShopMessageConfig, long>
    {
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public ShopMessageConfig GetInfoByShopId(long mallId, long shopId)
        {
            return base.Get(o => o.MallID == mallId && o.ShopID == shopId);
        }
    }
}
