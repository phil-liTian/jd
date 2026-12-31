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
    /// <summary>
    /// 第三方接口配置
    /// </summary>
    public class DeductInventoryConfigBusiness
    {
        #region GetInstance

        private static Lazy<DeductInventoryConfigBusiness> _instance = new Lazy<DeductInventoryConfigBusiness>(() => new DeductInventoryConfigBusiness());
        public static DeductInventoryConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 商品第三方接口配置信息
        /// </summary>
        DeductInventoryConfigRepository DeductInventoryConfigRep
        {
            get { return RepositoryContainer.Resolve<DeductInventoryConfigRepository>(); }
        }
        /// <summary>
        /// 获取该商场中指定商户的第三方接口配置信息
        /// </summary>
        /// <param name="mid">商场id</param>
        /// <returns></returns>
        public List<DeductInventoryConfig> GetListByMid(long mid)
        {
            return DeductInventoryConfigRep.GetListByMid(mid);
        }
    }
}
