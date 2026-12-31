using MongoDB.Driver;
using MongoDB.Driver.Linq;
using ShoppingMall.ClientApp.Repository;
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
        /// 根据商户集合获取商户配置
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="mallIds"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<ShopBaseConfig> GetListByShopIds(long groupId, List<long> mallIds, List<long> shopIds)
        {
            var list = ShopBaseConfigRep.GetList(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID));
            //if (groupId > 0 && shopIds.Exists(x => x > RepositoryConfig.VirtulShopID))
            //{
            //    list.Add(ShopBaseConfigRep.Get(x => x.GroupID == groupId));
            //}
            return list;
        }

        /// <summary>
        ///获取商户基本配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public ShopBaseConfig GetByShopId(long mallID, long shopId)
        {
            if (shopId >= RepositoryConfig.VirtulShopID)
            {
                return ShopBaseConfigRep.Get(o => o.ShopID == shopId);
            }
            return ShopBaseConfigRep.Get(o => o.MallID == mallID && o.ShopID == shopId);
        }

        /// <summary>
        /// 判断是否支持开票
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="shopIds"></param>
        /// <returns>item1 普票 item2 增票</returns>
        public Tuple<bool, bool> SupportInvoice(List<long> mallIds, List<long> shopIds)
        {
            List<long> shopIdList = shopIds.Where(x => x < RepositoryConfig.VirtulShopID).ToList();
            bool supportInvoce = ShopBaseConfigRep.Count(o => (mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID) || shopIds.Contains(o.ShopID)) && o.SupportInvoice) > 0;
            bool supportVATInvoce = ShopBaseConfigRep.Count(o => (mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID) || shopIds.Contains(o.ShopID)) && o.SupportInvoice && !o.SupportVATInvoice) == 0;
            return new Tuple<bool, bool>(supportInvoce, supportVATInvoce);
        }
        /// <summary>
        /// 判断是否支持券商品开票
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="shopIds"></param>
        /// <returns>item1 普票 item2 增票</returns>
        public bool SupportCouponInvoice(List<long> mallIds, List<long> shopIds)
        {
            return ShopBaseConfigRep.Count(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID) && o.SupportInvoice && o.SupportCouponInvoice) > 0;
        }


        /// <summary>
        ///获取商户基本配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public List<ShopBaseConfig> GetTakeOutShop(long mallID, List<long> shopIds)
        {
            var filter = ShopBaseConfigRepository.Filter.Where(x => x.MallID == mallID && x.ShowTakeOutProduct && shopIds.Contains(x.ShopID));

            var project = ShopBaseConfigRepository.Projection.Include(x => x.ShopID).Include(x => x.ShopName).Include(x => x.DeliveryArea).Include(x => x.ShopPickUpConfigs);
            return ShopBaseConfigRep.GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取集团配置
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public ShopBaseConfig GetByGroupID(long groupId)
        {
            var filter = ShopBaseConfigRepository.Filter.Where(x => x.GroupID == groupId);
            var project = ShopBaseConfigRepository.Projection.Include(x => x.ShopID).Include(x => x.ShopName);
            return ShopBaseConfigRep.Get(filter: filter, projection: project);
        }

    }
}
