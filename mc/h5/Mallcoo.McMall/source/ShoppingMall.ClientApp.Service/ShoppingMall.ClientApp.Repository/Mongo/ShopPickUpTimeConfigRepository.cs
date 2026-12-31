using ShoppingMall.Entity.Store;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 商户自提时间配置
    /// </summary>
    public class ShopPickUpTimeConfigRepository : ShoppingMallBaseRepository_Mongo<ShopPickUpTimeConfig, long>
    {
        /// <summary>
        /// 获取商户自提时间配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public ShopPickUpTimeConfig GetOne(long mallID, long shopID)
        {
            return this.Get(x => x.MallID == mallID && x.ShopID == shopID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
