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
    public class ShopBaseConfigBusiness
    {
        #region GetInstance

        private static Lazy<ShopBaseConfigBusiness> _instance = new Lazy<ShopBaseConfigBusiness>(() => new ShopBaseConfigBusiness());
        public static ShopBaseConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ShopBaseConfigRepository ShopBaseConfigRep
        {
            get { return RepositoryContainer.Resolve<ShopBaseConfigRepository>(); }
        }

        /// <summary>
        /// 获取商户的基础信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<ShopBaseConfig> GetListByShopIds(long mallID, List<long> shopIds)
        {

            return ShopBaseConfigRep.GetList(o => o.MallID == mallID && shopIds.Contains(o.ShopID));
        }

        /// <summary>
        ///获取商户基本配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public ShopBaseConfig GetByShopId(long mallID, long shopId)
        {

            return ShopBaseConfigRep.Get(o => o.MallID == mallID && o.ShopID == shopId);
        }

        /// <summary>
        /// 判断是否支持发票
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="shopIds"></param>
        /// <returns>item1 普票 item2 增票</returns>
        public Tuple<bool,bool> SupportInvoice(List<long> mallIds, List<long> shopIds)
        {
            bool supportInvoce= ShopBaseConfigRep.Count(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID) && o.SupportInvoice)>0;
            bool supportVATInvoce= ShopBaseConfigRep.Count(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID) && !o.SupportVATInvoice)==0;
            return new Tuple<bool, bool>(supportInvoce, supportVATInvoce);
        }
    }
}
