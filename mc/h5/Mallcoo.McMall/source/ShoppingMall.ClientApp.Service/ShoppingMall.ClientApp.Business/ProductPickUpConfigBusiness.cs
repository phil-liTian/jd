using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class ProductPickUpConfigBusiness
    {
        #region GetInstance

        private static Lazy<ProductPickUpConfigBusiness> _instance = new Lazy<ProductPickUpConfigBusiness>(() => new ProductPickUpConfigBusiness());
        public static ProductPickUpConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ProductPickUpConfigRepository  productPickUpConfigRep=> RepositoryContainer.Resolve<ProductPickUpConfigRepository>();

        /// <summary>
        /// 获取商品自提配置
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductPickUpConfig Get(long productID) {
            return productPickUpConfigRep.Get(o => o.ProductID == productID && o.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 根据商品ID集合获取商品的自提配置
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductPickUpConfig> GetList(IEnumerable<long> productIds) {
            return productPickUpConfigRep.GetList(o => productIds.Contains(o.ProductID)&& o.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
