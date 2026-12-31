using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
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
    public class MallShopBusiness
    {
        #region GetInstance

        private static Lazy<MallShopBusiness> _instance = new Lazy<MallShopBusiness>(() => new MallShopBusiness());
        public static MallShopBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region init
        /// <summary>
        /// 商户信息表
        /// </summary>
        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();
        #endregion

        /// <summary>
        /// 获取商场商户信息
        /// </summary>
        /// <param name="mallShopIdDic"></param>
        /// <returns></returns>
        public List<ShopInfoModel> GetShopByIDsFromLocal(Dictionary<long, List<long>> mallShopIdDic)
        {
            var mallIds = mallShopIdDic.Select(o => o.Key);
            var shopIds = mallShopIdDic.SelectMany(o => o.Value);
            var shops = shopShowConfigRep.GetList(o => mallIds.Contains(o.MallID) && shopIds.Contains(o.ShopID));
            var dict = shops.GroupBy(o => new { o.MallID, o.MallName }).ToDictionary(o => o.Key, o => o);
            List<ShopInfoModel> result = new List<ShopInfoModel>();

            #region 拼接结果集并返回
            foreach (var mallshops in dict)
            {
                foreach (var shop in mallshops.Value)
                {
                    result.Add(new ShopInfoModel()
                    {
                        MallID = shop.MallID,
                        MallName = shop.MallName,
                        ShopID = shop.ShopID,
                        ShopName = shop.ShopName,
                        ShopCode = shop.ShopCode,
                    });
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 本地库获取商户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public ShopShowConfig GetShop(long mallID, long shopID)
        {
            var shopShowConfig = shopShowConfigRep.Get(x => x.MallID == mallID && x.ShopID == shopID);
            #region 兼容虚拟商户
            if (shopShowConfig == null && shopID == BusinessConfig.VirtulShopID)
            {
                return new ShopShowConfig() { MallID = mallID, ID = BusinessConfig.VirtulShopID, ShopName = BusinessConfig.VirtulShopName };
            }
            #endregion
            return shopShowConfig;
        }

        /// <summary>
        /// 获取商场自营商户列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<ShopShowConfig> GetMallShops(long mallID, List<long> shopIds = null)
        {
            var filter = ShopShowConfigRepository.Filter.Where(x => x.MallID == mallID && x.IsShowOnShopList && x.IsMallShop);
            if (shopIds != null && shopIds.Count > 0)
            {
                filter = ShopShowConfigRepository.Filter.And(filter, ShopShowConfigRepository.Filter.Where(x => shopIds.Contains(x.ShopID)));
            }
            var project = ShopShowConfigRepository.Projection.Exclude(x => x.CreatorTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                                .Exclude(x => x.Updater).Exclude(x => x.UpdaterTime).Exclude(x => x.UpdaterID);
            var sort = ShopShowConfigRepository.Sort.Descending(x => x.ID);
            return shopShowConfigRep.GetList(filter: filter, projection: project, sort: sort);
        }


    }
}
