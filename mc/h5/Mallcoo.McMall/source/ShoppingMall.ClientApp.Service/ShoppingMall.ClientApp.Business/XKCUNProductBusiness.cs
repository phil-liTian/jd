using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 享库存商品相关
    /// </summary>
    public class XKCUNProductBusiness
    {
        #region GetInstance
        private static Lazy<XKCUNProductBusiness> _instance = new Lazy<XKCUNProductBusiness>(() => new XKCUNProductBusiness());

        public static XKCUNProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="productIds"></param>
        /// <param name="sortType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ProductSModel> GetProducts(UnitOfWork work,long mallId, List<long> productIds, int sortType = 1, int pageIndex = 1, int pageSize = 10)
        {
            var query = work.ProductRep.GetXKCUNProducts(productIds, mallId, sortType);
            
            return query.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(x => new ProductSModel
            {
                ID = x.ID,
                Name = x.Name,
                ProductPrepaidType = x.ProductPrepaidType,
                ProductSource3TP = x.ProductSource3TP,
                ShopID = x.ShopID,
                StoreCount = x.StoreCount,
                SaleCount = x.SaleCount,
                OnSaleStatus=x.OnSaleStatus,
                PlatformLimitType = x.PlatformLimitType,
                ProductPlatform=x.ProductPlatform
                
            }).ToList();
        }

    }
}
