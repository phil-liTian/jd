using Mall.Entity;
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
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopBusiness
    {
        #region GetInstance

        private static Lazy<ShopBusiness> _instance = new Lazy<ShopBusiness>(() => new ShopBusiness());
        public static ShopBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Init
        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private ShopBaseConfigRepository ShopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigRepository>();
        #endregion

        private ShopBusiness()
        { }

        /// <summary>
        /// 获取商户详情
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public Shop Get(long sid)
        {
            if (sid == RepositoryConfig.VirtulShopID)
            {
                return new Shop() { ID = RepositoryConfig.VirtulShopID, Name = GetVirtulShopName(0) };
            }
            //else if (sid > RepositoryConfig.VirtulShopID)
            //{
            //    return new Shop() { ID = sid, Name = GetGroupVirtualShopName(sid) };
            //}
            return CommonBusiness.GetInstance.GetShop(sid);
        }

        /// <summary>
        /// 根据商户id集合获取对应的商户列表
        /// </summary>
        /// <param name="ids">商户id集合</param>
        /// <param name="mallID">MallID</param>
        /// <returns></returns>
        public List<Shop> GetListByIds(List<long> ids, long mallId)
        {
            var shopList = CommonBusiness.GetInstance.GetShopList(ids, mallId);
            #region 兼容虚拟商户
            if (ids.Contains(RepositoryConfig.VirtulShopID))
            {
                shopList.Insert(0, new Shop() { ID = RepositoryConfig.VirtulShopID, Name = GetVirtulShopName(0) });
            }

            //if (ids.Exists(x => x > RepositoryConfig.VirtulShopID))
            //{
            //    var groupVirtulShopIds = ids.Where(x => x > RepositoryConfig.VirtulShopID).ToList();
            //    var shopShowConfigs = ShopShowConfigRep.GetList(x => groupVirtulShopIds.Contains(x.ShopID) && x.MallID == mallId);
            //    shopList.AddRange(shopShowConfigs.Select(x => new Shop { ID = x.ShopID, Name = x.ShopName }).ToList());
            //}
            #endregion
            return shopList;
        }

        /// <summary>
        /// 根据商户id集合获取对应的商户列表
        /// </summary>
        /// <param name="ids">商户id集合</param>
        /// <param name="mallID">MallID</param>
        /// <returns></returns>
        public List<ShopShowConfig> GetListByIds(List<long> ids, List<long> mallIds)
        {
            return ShopShowConfigRep.GetList(x => ids.Contains(x.ShopID) && mallIds.Contains(x.MallID));
        }

        /// <summary>
        /// 根据商场ID获取其下所有商户信息的接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public List<Shop> GetShopListByMid(long mallId, Mc.Mall.Enum.Status status = Mc.Mall.Enum.Status.Normal)
        {
            var shopList = CommonBusiness.GetInstance.GetShopListByMid(mallId, status);
            shopList.Insert(0, new Shop() { ID = RepositoryConfig.VirtulShopID, Name = GetVirtulShopName(0) });
            return shopList;
        }

        /// <summary>
        /// 获取商户名
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public string GetShopName(long sid)
        {
            if (sid == RepositoryConfig.VirtulShopID)
            {
                return GetVirtulShopName(0);
            }
            var shop = CommonBusiness.GetInstance.GetShop(sid);
            return shop != null ? shop.Name : string.Empty;
        }

        /// <summary>
        /// 获取商户别名
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public string GetSecondaryName(long sid)
        {
            var shop = CommonBusiness.GetInstance.GetShop(sid);
            return shop != null ? shop.SecondaryName : string.Empty;
        }

        #region 获取展示在首页的商户模块配置
        /// <summary>
        /// 获取展示在首页的商户模块配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public List<ShopShowConfig> GetShopShowConfigList(long mallID, string shopName, int pageIndex = 1, int pageSize = 10)
        {
            return ShopShowConfigRep.GetListByMallID(mallID, shopName, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取商场下商户的展示配置集合的数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <returns></returns>
        public long GetCountByMallID(long mallID, string shopName)
        {
            return ShopShowConfigRep.GetCountByMallID(mallID, shopName);
        }
        #endregion

        #region 获取首页不显示的商户id集合
        /// <summary>
        /// 获取不在首页显示的商户Id 集合
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public IEnumerable<long> GetForbiddenShopIdByMallId(long mallId)
        {
            return ShopShowConfigRep.GetForbiddenShopIdByMallId(mallId);
        }

        /// <summary>
        /// 获取指定shopids是否被禁用
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<long> GetForbiddenShopId(long mallId, List<long> shopIds)
        {
            if (shopIds == null || shopIds.Count == 0)
            {
                return new List<long>();
            }
            return ShopShowConfigRep.GetForbiddenShopId(mallId, shopIds);
        }


        /// <summary>
        /// 获取指定shopids是否被禁用
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<long> GetForbiddenShopId(List<long> mallIds, List<long> shopIds)
        {
            if (shopIds == null || shopIds.Count == 0)
            {
                return new List<long>();
            }
            return ShopShowConfigRep.GetForbiddenShopId(mallIds, shopIds);
        }

        /// <summary>
        /// 判断商户是否在前端展示
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public bool ShopIsShow(long mallId, long shopId)
        {
            return ShopShowConfigRep.Get(x => x.MallID == mallId && x.ShopID == shopId)?.IsShowOnShopList ?? false;
        }
        #endregion

        /// <summary>
        /// 获取虚拟商户名称
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public string GetVirtulShopName(long mallId)
        {
            if (mallId == 0)
            {
                var config = ShopBaseConfigRep.Get(x => x.ShopID == RepositoryConfig.VirtulShopID && x.MallID == 0);
                return config?.ShopName ?? RepositoryConfig.VirtulShopName;
            }
            var ShopConfig = ShopShowConfigRep.Get(x => x.MallID == mallId && x.ShopID == RepositoryConfig.VirtulShopID);
            return ShopConfig?.ShopName ?? RepositoryConfig.VirtulShopName;
        }

        /// <summary>
        /// 获取商户详情
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public Shop GetInfo(long sid)
        {
            if (sid == RepositoryConfig.VirtulShopID)
            {
                return new Shop() { ID = RepositoryConfig.VirtulShopID, Name = GetVirtulShopName(0) };
            }
            return CommonBusiness.GetInstance.GetInfo(sid);
        }

        /// <summary>
        /// 获取集团虚拟商户名
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public string GetGroupVirtualShopName(long shopId)
        {
            return ShopBaseConfigRep.Get(x => x.ShopID == shopId)?.ShopName ?? "";
        }
    }
}
