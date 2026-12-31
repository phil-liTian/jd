using Mc.Mall.Service.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场商户
    /// </summary>
    public class MallShopController : BaseController
    {
        /// <summary>
        /// 获取电商的商场下的商户
        /// </summary>
        /// <param name="MallId"></param>
        /// <returns></returns>
        public JsonResult GetECShops(long MallId)
        {
            var api = string.Format(CMSAPIUrlConfig.MallShop_GetECShops, MallId);
            var result = CMSAPIClient._client.Get<Result<List<ShopInfoModel>>>(api);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new { model = result.Data });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }

        /// <summary>
        /// 获取电商下所有使用的商场
        /// </summary>
        /// <returns></returns>
        public JsonResult GetOpenedMalls()
        {
            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);

            if (resultMalls.Code == CodeEnum.Success)
            {
                return Json(new { model = resultMalls.Data });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }

        /// <summary>
        /// 商户入驻
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ShopSettleIn(ShopSettleInRequest request)
        {

            var result = CMSAPIClient._client.Post<ShopSettleInRequest, Result>(CMSAPIUrlConfig.Shop_SettleIn, request);
            return Json(result);
        }

        /// <summary>
        /// 根据商户ID集合获取商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetShopByIds(GetShopByIdsRequest request)
        {
            var result = CMSAPIClient._client.Post<GetShopByIdsRequest, Result<List<ShopCompact>>>(CMSAPIUrlConfig.Shop_GetByIds, request);
            return Json(result);
        }
    }
}