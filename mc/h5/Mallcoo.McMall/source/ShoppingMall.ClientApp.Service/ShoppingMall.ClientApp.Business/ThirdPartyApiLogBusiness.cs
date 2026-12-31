using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 第三方接口调用日志
    /// </summary>
    public class ThirdPartyApiLogBusiness
    {
        #region GetInstance
        private static Lazy<ThirdPartyApiLogBusiness> _instance = new Lazy<ThirdPartyApiLogBusiness>(() => new ThirdPartyApiLogBusiness());
        public static ThirdPartyApiLogBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        ThirdPartyApiLogRepository ThirdPartyApiLogRep
        {
            get { return RepositoryContainer.Resolve<ThirdPartyApiLogRepository>(); }
        }

        public ThirdPartyApiLogBusiness() { }

        /// <summary>
        /// 新增一条接口调用日志
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result<ThirdPartyApiLog> Add(ThirdPartyApiLog model)
        {
            Result<ThirdPartyApiLog> result = new Result<ThirdPartyApiLog>();
            result.Data = ThirdPartyApiLogRep.Add(model);
            return result;
        }
    }
}
