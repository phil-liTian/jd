using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.MallShop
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
        /// 根据商户集合获取商户配置
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallIds"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<ShopBaseConfig> GetListByShopIds(long groupId, List<long> mallIds, List<long> shopIds)
        {
            var list = ShopBaseConfigRep.GetList(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID));
            //if (groupId > 0 && shopIds.Exists(x => x > BusinessConfig.VirtulShopID))
            //{
            //    list.Add(ShopBaseConfigRep.Get(x => x.GroupID == groupId));
            //}
            return list;
        }
    }
}
