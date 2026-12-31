using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 客户端分类与商品对应关系
    /// </summary>
    public class ProductCategoryMapRepository : ShoppingMallBaseRepository_Mongo<ProductCategoryMap, long>
    {

        #region 指定商品在分类中的 显示/隐藏 操作
        /// <summary>
        /// 指定商品在分类中的 显示/隐藏 操作
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="IsDisplayOn">是否展示</param>
        public void ProductDisplay(long mallID, long productID, bool IsDisplayOn)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ProductID == productID && x.ProductSource == ProductSource.SelfCreated);
            var update = Update.Set(x => x.IsDisplayOnList, IsDisplayOn);

            base.UpdateOne(filter: filter, update: update);
        }
        #endregion

        #region 批量操作指定商品在分类中的 显示/隐藏 操作
        /// <summary>
        /// 指定商品在分类中的 显示/隐藏 操作
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="IsDisplayOn">是否展示</param>
        public void ProductDisplayBatch(long mallID, List<long> productIDs, bool IsDisplayOn)
        {
            var filter = Filter.Where(x => x.MallID == mallID && productIDs.Contains(x.ProductID) && x.ProductSource == ProductSource.SelfCreated);
            var update = Update.Set(x => x.IsDisplayOnList, IsDisplayOn);

            base.UpdateMany(filter: filter, update: update);
        }
        #endregion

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

            return base.GetList(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 通过商品ID查询对应关系
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductCategoryMap GetList(long productID)
        {

            var item = this.Get(r => r.ProductID == productID);
            if (item == null)
            {
                item = new ProductCategoryMap();
            }
            return item;
        }

        /// <summary>
        /// 获取商场下指定商品对应的商品分组信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductCategoryMap GetByProductIDForGroup(long mallID, long productID)
        {
            List<long> productIDList = new List<long>() { productID };

            List<ProductCategoryMap> pcMapList = GetListByProductIDsForGroup(mallID, productIDList);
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
        public List<ProductCategoryMap> GetListByProductIDsForGroup(long mallID, List<long> productIDs)
        {
            ProductSource productSource = ProductSource.GroupPublicProduct;
            var filter = Filter.Where(x => x.MallID == mallID && productIDs.Contains(x.ProductID) && x.ProductSource == productSource);

            return base.GetList(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
