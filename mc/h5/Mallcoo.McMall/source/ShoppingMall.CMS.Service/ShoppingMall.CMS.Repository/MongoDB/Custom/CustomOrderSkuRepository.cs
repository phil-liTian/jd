using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 订单商品明细
    /// </summary>
    public class CustomOrderSkuRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderSku, long>
    {

        /// <summary>
        /// 根据商品码 获取订单商品明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="barCode"></param>
        /// <returns></returns>
        public CustomOrderSku GetOrderSku(long mallID, long shopID, string barCode)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ShopID == shopID && x.BarCode == barCode);
            return Get(filter);
        }

    }
}
