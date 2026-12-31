using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core.APIClient
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopClient
    {
        /// <summary>
        /// 获取该商场下默认的一个商户实体（ShopID升序排列，取第一个）
        /// </summary>
        /// <returns></returns>
        public static ResponseModel<ShopSModel> GetShopDefault()
        {
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<ShopSModel>>(ClientAPIUrlConfig.Shop_GetDefault);
        }

        /// <summary>
        /// 获取指定的商户实体
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public static ResponseModel<ShopSModel> GetShop(long sid)
        {
            var data = new Dictionary<string, string>() {
                {"sid",sid.ToString()}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<ShopSModel>>(ClientAPIUrlConfig.Shop_Get, data);
        }
    }
}
