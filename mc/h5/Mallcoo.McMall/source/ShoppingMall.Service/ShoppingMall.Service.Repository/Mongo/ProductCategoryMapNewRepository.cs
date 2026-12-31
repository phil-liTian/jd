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
    public class ProductCategoryMapNewRepository:ShoppingMallBaseRepository_Mongo<ProductCategoryMap, long>
    {

        /// <summary>
        /// 根据分类Id 获取对应的productId（只返回productId）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public List<ProductCategoryMap> GetListByCategoryId(long mallId,long categoryId) {
            var filter = Filter.Where(x => x.MallID == mallId && x.CustomerCategoryIDList != null&&x.CustomerCategoryIDList.Contains(categoryId));
            var project = Projection.Include(x => x.ProductID);
            return this.GetList(filter: filter, projection: project);
        }
    }
}
