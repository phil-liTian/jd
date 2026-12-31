using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Web.Util.Cache;
using Mc.ClientUser.Service.ContractModel;

namespace ShoppingMall.CMS.WebSite.Core.APIClient
{
    public static class MallShopClient
    {
        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public static ShopCompact GetShopCompact(long shopID)
        {
            var data = new Dictionary<string, string> { { "shopID", shopID.ToString() } };

            ShopCompact shop = null;
            var result = CMSAPIClient._client.Get<Result<ShopCompact>>(CMSAPIUrlConfig.MallShop_GetShopCompact, data);
            if (result.Code == CodeEnum.Success)
            {
                shop = result.Data;
            }
            return shop;
        }


        ///// <summary>
        ///// 获取商户信息
        ///// </summary>
        ///// <param name="shopID"></param>
        ///// <returns></returns>
        //public static ShopCompact GetShopCompact(long shopID)
        //{
        //    var cacheKey = string.Format("shopID-{0}", shopID);
        //    var cache = System.Runtime.Caching.MemoryCache.Default;
        //    var shop = cache.Get(cacheKey) as ShopCompact;
        //    if (shop == null)
        //    {
        //        var data = new Dictionary<string, string>();
        //        data.Add("shopID", shopID.ToString());

        //        var result = CMSAPIClient._client.Get<Result<ShopCompact>>(CMSAPIUrlConfig.MallShop_GetShopCompact, data);
        //        if (result.Code == CodeEnum.Success)
        //        {
        //            shop = result.Data;
        //            //cache.AddOrGetExisting(cacheKey, shop);
        //            //加一个有超时时间的cache缓存
        //            cache.AddOrGetExistingWithTimeout<ShopCompact>(cacheKey, shop, 60 * 15);
        //        }
        //    }

        //    return shop;
        //}

        /// <summary>
        /// 获取商场信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static MallCompact GetMallCompact(long mallID)
        {
            var cacheKey = string.Format("mallID-{0}", mallID);
            var cache = System.Runtime.Caching.MemoryCache.Default;
            var mall = cache.Get(cacheKey) as MallCompact;
            if (mall == null)
            {
                var data = new Dictionary<string, string>();
                data.Add("mallID", mallID.ToString());

                var result = CMSAPIClient._client.Get<Result<MallCompact>>(CMSAPIUrlConfig.MallShop_GetMallCompact, data);
                if (result.Code == CodeEnum.Success)
                {
                    mall = result.Data;
                    cache.AddOrGetExisting(cacheKey, mall);
                }
            }

            return mall;
        }

        /// <summary>
        /// 获取商场配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static List<MemberCardConfigModel> GetMallConfig(long mallID)
        {
            List<MemberCardConfigModel> response = new List<MemberCardConfigModel>();

            var getMemberCardConfigRequest = new Mc.ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            };

            var getMemberCardConfigResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(getMemberCardConfigRequest);

            if (getMemberCardConfigResponse.Code != (int)CodeEnum.Success || getMemberCardConfigResponse.Data == null || getMemberCardConfigResponse.Data.Count <=0)
            {
                return response;
            }

            response = getMemberCardConfigResponse.Data;

            return response;
        }
    }
}
