using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class ProductExpandRepository : ShoppingMallBaseRepository_Mongo<ProductExpand, long>
    {


        /// <summary>
        /// 根据商品id集合获取（返回很少字段，需注意）
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductExpand> GetBaseList(List<long> productIds) {
            var filter = Filter.Where(x => productIds.Contains(x.ProductId));
            var project = Projection.Include(x => x.ProductId).Include(x => x.StartNum);
            return this.GetList(filter, project);
        }
        

        /// <summary>
        /// 根据商品id获取（返回很少字段，需注意）
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public ProductExpand GetBase(long productId) {
            var filter = Filter.Where(x => productId==(x.ProductId));
            var project = Projection.Include(x => x.ProductId).Include(x => x.StartNum);
            return this.Get(filter, project);
        }

    }
}
