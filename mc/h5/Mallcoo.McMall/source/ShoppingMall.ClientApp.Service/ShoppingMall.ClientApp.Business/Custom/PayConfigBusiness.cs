using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 线下支付配置
    /// </summary>
    public class PayConfigBusiness
    {
        #region GetInstance
        private static Lazy<PayConfigBusiness> _instance = new Lazy<PayConfigBusiness>(() => new PayConfigBusiness());

        public static PayConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        PayConfigRepository payConfigRep => RepositoryContainer.Resolve<PayConfigRepository>();
        #endregion

        /// <summary>
        /// 获取线下支付配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public PayConfig GetPayConfig(long mallId) {
            return payConfigRep.Get(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
