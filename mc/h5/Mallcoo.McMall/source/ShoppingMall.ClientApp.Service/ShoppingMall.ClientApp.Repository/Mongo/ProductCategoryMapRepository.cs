using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 商品与分类关系
    /// </summary>
    public class ProductCategoryMapRepository : ShoppingMallBaseRepository_Mongo<ProductCategoryMap, long>
    {
        #region 获取指定分类下，需要在商品列表中展示的商品分类列表
        /// <summary>
        /// 获取指定分类下，需要在商品列表中展示的商品分类列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cids">商品分类ID集合(CustomCategoryID)</param>
        /// <returns></returns>
        public List<ProductCategoryMap> GetDOLListByCIds(long mallID, IEnumerable<long> cids = null)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.IsDisplayOnList);
            if (cids != null && cids.Count() > 0)
            {
                filter = filter & Filter.AnyIn(x => x.CustomerCategoryIDList, cids);
            }
            var projection = Projection.Include(x => x.ProductID);

            return GetList(filter);
        }

        /// <summary>
        /// 获取指定分类下，需要在商品列表中展示的商品分类列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cids">商品分类ID集合(CustomCategoryID)</param>
        /// <returns></returns>
        public List<ProductCategoryMap> GetHideListByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && !x.IsDisplayOnList);
           
            var projection = Projection.Include(x => x.ProductID);

            return GetList(filter);
        }

        #endregion
    }
}
