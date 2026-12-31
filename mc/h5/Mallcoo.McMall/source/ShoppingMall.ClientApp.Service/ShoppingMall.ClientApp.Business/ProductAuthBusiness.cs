using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Entity.ProductV2;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 商品会员权限
    /// </summary>
    public class ProductAuthBusiness
    {
        #region GetInstance

        private static Lazy<ProductAuthBusiness> _instance = new Lazy<ProductAuthBusiness>(() => new ProductAuthBusiness());
        public static ProductAuthBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        #endregion

        private ProductAuthBusiness()
        {
        }
        /// <summary>
        /// 获取商品的会员权限配置
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<ProductAuth> GetVipRights(UnitOfWork work, IEnumerable<long> productIDs, long mallID)
        {
            var mallConfig = mallConfigRep.GetByMallID(mallID) ?? new MallConfig();
            if (mallConfig.AllMemberLimit)
            {
                List<ProductAuth> productAuths = new List<ProductAuth>();
                foreach (var productID in productIDs)
                {
                    ProductAuth productAuth = new ProductAuth();
                    productAuth.ProductID = productID;
                    productAuth.MallID = mallID;
                    productAuth.VIPCardLevels = string.Join(",", mallConfig.VIPCardLevels ?? new List<long>());
                    productAuth.MallCardLevels = string.Join(",", mallConfig.MallCardLevels ?? new List<long>());
                    productAuths.Add(productAuth);
                }
                return productAuths;
            }
            return work.ProductAuthRep.GetAuthByProductAndMallID(productIDs, mallID).ToList();
        }

        /// <summary>
        ///获取商品会员权限配置
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductAuth GetVipRight(UnitOfWork work, long mallID, long productID)
        {
            var mallConfig = mallConfigRep.GetByMallID(mallID) ?? new MallConfig();
            if (!mallConfig.IsVipOnly.HasValue || !mallConfig.IsVipOnly.Value)
            {
                return new ProductAuth();
            }
            ProductAuth productAuth = work.ProductAuthRep.Get(A => A.ProductID == productID && A.MallID == mallID && A.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (productAuth != null && (!string.IsNullOrEmpty(productAuth.MallCardLevels) || !string.IsNullOrWhiteSpace(productAuth.VIPCardLevels)))
            {
                return productAuth;
            }
            if (mallConfig.AllMemberLimit)
            {
                productAuth = new ProductAuth();
                productAuth.ProductID = productID;
                productAuth.MallID = mallID;
                productAuth.VIPCardLevels = string.Join(",", mallConfig.VIPCardLevels ?? new List<long>());
                productAuth.MallCardLevels = string.Join(",", mallConfig.MallCardLevels ?? new List<long>());
                return productAuth;
            }
            return productAuth;
        }

    }
}
