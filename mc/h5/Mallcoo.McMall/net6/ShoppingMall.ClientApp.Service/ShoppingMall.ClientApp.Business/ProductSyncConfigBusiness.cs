using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 公共商品库商品同步配置
    /// </summary>
    public class ProductSyncConfigBusiness
    {

        #region GetInstance
        private static Lazy<ProductSyncConfigBusiness> _instance = new Lazy<ProductSyncConfigBusiness>(() => new ProductSyncConfigBusiness());

        public static ProductSyncConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private General.GeneralRepository.ProductSyncConfigRepository ProductSyncConfigRep => RepositoryContainer.Resolve<General.GeneralRepository.ProductSyncConfigRepository>();

        #endregion

        /// <summary>
        /// 获取指定商场的所有第三方渠道
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public List<ProductSource3TP> Get3TPsByMallID(long mallID)
        {
            return ProductSyncConfigRep.Get3TPsByMallID(mallID);
        }
    }
}
