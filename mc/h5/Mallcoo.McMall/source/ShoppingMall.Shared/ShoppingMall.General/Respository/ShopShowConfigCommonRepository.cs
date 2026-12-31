using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Respository
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopShowConfigCommonRepository : ShoppingMallBaseRepository_Mongo<ShopShowConfig, long>
    {
        /// <summary>
        /// 判断是否是自营商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public bool IsMallShop(long mallId, long shopId)
        {
            return this.Count(x => x.MallID == mallId && x.ShopID == shopId && x.IsMallShop) > 0;
        }
    }
}
