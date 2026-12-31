using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 适用商户
    /// </summary>
    public class SuitShopBusiness
    {
        #region GetInstance

        private static Lazy<SuitShopBusiness> _instance = new Lazy<SuitShopBusiness>(() => new SuitShopBusiness());
        public static SuitShopBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        SuitShopRepository suitShopRep => RepositoryContainer.Resolve<SuitShopRepository>();
        #endregion


        /// <summary>
        /// 获取指定区域的TargetId集合
        /// </summary>
        /// <param name="prceId"></param>
        /// <param name="cityId"></param>
        /// <param name="areaId"></param>
        /// <param name="suitShopType"></param>
        /// <returns></returns>
        public List<long> GetTargetIds(int prceId, int cityId, int areaId, SuitShopType suitShopType = SuitShopType.XKCUN) {
            return suitShopRep.GetTargetIds(prceId, cityId, areaId, suitShopType);
        }
    }
}
