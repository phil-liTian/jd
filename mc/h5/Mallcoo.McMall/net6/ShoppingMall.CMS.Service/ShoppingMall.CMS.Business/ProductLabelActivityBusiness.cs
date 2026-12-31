using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ProductLabelActivityBusiness
    {
        #region GetInstance

        private static Lazy<ProductLabelActivityBusiness> _instance = new Lazy<ProductLabelActivityBusiness>(() => new ProductLabelActivityBusiness());
        public static ProductLabelActivityBusiness GetInstance => _instance.Value;
        private ProductLabelActivityBusiness()
        { }
        #endregion

        /// <summary>
        /// 商品标签活动
        /// </summary>
        ProductLabelActivityRepository productLabelActivityRep => RepositoryContainer.Resolve<ProductLabelActivityRepository>();



    }
}
