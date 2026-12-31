using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ShopMessageConfigBusiness
    {
        #region GetInstance

        private static Lazy<ShopMessageConfigBusiness> _instance = new Lazy<ShopMessageConfigBusiness>(() => new ShopMessageConfigBusiness());
        public static ShopMessageConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ShopMessageConfigRepository ShopMessageConfigRep
        {
            get { return RepositoryContainer.Resolve<ShopMessageConfigRepository>(); }
        }

        /// <summary>
        /// 获取对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public Result<ShopMessageConfig> GetInfo(long mallId, long shopId)
        {
            Result<ShopMessageConfig> result = new Result<ShopMessageConfig>();
            result.Data= ShopMessageConfigRep.GetInfoByShopId(mallId, shopId);
            return result;
        }

        /// <summary>
        /// 保存对象
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public Result<long> Save(ShopMessageConfig m)
        {
            Result<long> result = new Result<long>();
            try
            {
                result.Data = ShopMessageConfigRep.Save(m);
            }
            catch (Exception e)
            {

                result.Code=CodeEnum.Error;
                result.Message = e.Message;
            }
           
            return result;

        }

    }
}
