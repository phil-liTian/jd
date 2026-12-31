using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ProductCategoryMapRepository : ShoppingMallBaseRepository_Mongo<ProductCategoryMap, long>
    {
        /// <summary>
        /// 获取商场下指定商品对应的商品分组信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductCategoryMap GetByProductID(long mallID, long productID)
        {
            List<long> productIDList = new List<long>() { productID };

            List<ProductCategoryMap> pcMapList = GetListByProductIDs(mallID, productIDList);
            if (pcMapList != null && pcMapList.Count > 0)
            {
                return pcMapList[0];
            }
            return null;
        }

        /// <summary>
        /// 获取商场下指定商品对应的商品分组信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public List<ProductCategoryMap> GetListByProductIDs(long mallID, IEnumerable<long> productIDs)
        {
            ProductSource productSource = ProductSource.PublicProduct;
            if (mallID > 0) { productSource = ProductSource.SelfCreated; }
            var filter = Filter.Where(x => x.MallID == mallID && productIDs.Contains(x.ProductID) && x.ProductSource == productSource);
            var project = Projection.Include(x => x.ProductID).Include(x => x.CustomerCategoryIDList);
            return base.GetList(filter: filter,projection: project, readPreference: ReadPreference.PrimaryPreferred);
        }

    }
}
