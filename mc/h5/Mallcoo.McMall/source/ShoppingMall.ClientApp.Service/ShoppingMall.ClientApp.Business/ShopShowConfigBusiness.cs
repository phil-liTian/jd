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
    /// 商铺列表
    /// </summary>
    public class ShopShowConfigBusiness
    {
        #region GetInstance
        private static Lazy<ShopShowConfigBusiness> _instance = new Lazy<ShopShowConfigBusiness>(() => new ShopShowConfigBusiness());

        public static ShopShowConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ShopShowConfigBusiness()
        { }


        ShopShowConfigRepository showConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();
      


        /// <summary>
        /// 商户搜索
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<ShopShowConfig> Search(long mallID,string keyword,int count) {
           return showConfigRep.Search(mallID, keyword, count);
        }

        /// <summary>
        /// 商户搜索
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<ShopShowConfig> Search(long mallID, List<long> shopIds)
        {
            return showConfigRep.Search(mallID, shopIds);
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public ShopShowConfig GetInfo(long mallID,long shopID) {
            return showConfigRep.Get(x => x.MallID == mallID && x.ShopID == shopID);
        }
    }
}
