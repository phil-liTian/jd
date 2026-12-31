using Mall.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 支付类型
    /// </summary>
    public class PayTypeConfigBusiness
    {
        #region GetInstance

        private static Lazy<PayTypeConfigBusiness> _instance = new Lazy<PayTypeConfigBusiness>(() => new PayTypeConfigBusiness());
        public static PayTypeConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private PayTypeConfigBusiness()
        { }

        PayTypeConfigRepository PayTypeConfigShopRep
        {
            get { return RepositoryContainer.Resolve<PayTypeConfigRepository>(); }
        }

        MpPayConfigRepository MpPayConfigRep
        {
            get { return RepositoryContainer.Resolve<MpPayConfigRepository>(); }
        }

        /// <summary>
        /// 获取该商场的支付类型
        /// </summary>
        /// <param name="mallID">商场Id</param>
        /// <returns></returns>
        public PayTypeConfig GetByMallID(long mid)
        {
            return PayTypeConfigShopRep.GetByMallID(mid).FirstOrDefault();
        }

        #region 根据支付配置类型、支付对象获取公众平台配置对象
        /// <summary>
        /// 根据支付配置类型、支付对象获取公众平台配置对象
        /// </summary>
        /// <param name="target"></param>
        /// <param name="configType"></param>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public MpPayConfig GetPayConfigByPayTargetAndConfigType(PayTarget target, PayConfigType configType, long? mid, long? sid = null)
        {
            switch (configType)
            {
                case PayConfigType.Mall:
                    if (mid.HasValue)
                    {
                        return MpPayConfigRep.Get(x => x.PayTargetList.Contains((int)target) && x.ConfigType == (int)configType && x.MallID == mid);
                    }
                    break;
                case PayConfigType.Shop:
                    if (sid.HasValue)
                    {
                        return MpPayConfigRep.Get(x => x.PayTargetList.Contains((int)target) && x.ConfigType == (int)configType && x.MallID == sid);
                    }
                    break;
                default:
                    break;
            }
            return null;
        }
        #endregion
    }
}
