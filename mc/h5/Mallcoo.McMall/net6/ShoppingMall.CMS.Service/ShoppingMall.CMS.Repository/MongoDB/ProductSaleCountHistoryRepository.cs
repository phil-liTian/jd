using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商品销量历史
    /// </summary>
    public class ProductSaleCountHistoryRepository : ShoppingMallBaseRepository_Mongo<ProductSaleCountHistory, string>
    {
        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <param name="saleCount"></param>
        public void InsertData(long mallID, long shopID, long productID, int saleCount,DateTime?time)
        {
            Insert(new ProductSaleCountHistory(mallID, shopID, productID, saleCount, time));
        }
    }
}
