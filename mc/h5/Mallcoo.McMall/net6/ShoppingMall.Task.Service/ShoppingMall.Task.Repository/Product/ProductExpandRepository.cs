using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 商品扩展表
    /// </summary>
    public class ProductExpandRepository : ShoppingMallBaseRepository_Mongo<ProductExpand, long>
    {
        /// <summary>
        /// 根据商品ID获取其对应的扩展信息
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductExpand GetByProductID(long productID)
        {
            var filter = Filter.Where(x => x.ProductId == productID);
            return Get(filter);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="productId">商品ID</param>
        /// <param name="tax"></param>
        /// <param name="categoryCode"></param>
        public void UpdateInfo(long productId, decimal tax, string categoryCode)
        {
            var filter = Filter.Where(x => x.ProductId == productId);
            var update = Update.Set(x => x.Tax, tax).Set(x => x.TaxCategoryCode, categoryCode);

            UpdateOne(filter, update);
        }
    }
}
