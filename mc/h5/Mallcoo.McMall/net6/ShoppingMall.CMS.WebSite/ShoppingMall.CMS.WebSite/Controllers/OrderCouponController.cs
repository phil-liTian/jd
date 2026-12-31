using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.OrderCouon;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 订单券相关
    /// </summary>
    public class OrderCouponController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// 获取抖音码 列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DouYinCodeVerifyRecord)]
        public async Task<IActionResult> QueryList(GetCouponListRequest request) {
            var result =await CMSAPIClient._client.PostAsync<GetCouponListRequest, PageResult<List<GetCouponListModel>>>(CMSAPIUrlConfig.Order_Coupon_Search, request);
            return Json(result);
        }


        /// <summary>
        /// 获取抖音码 列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DouYinCodeVerifyRecord)]
        public async Task<IActionResult> Export(GetCouponListRequest request) {
            var result =await CMSAPIClient._client.PostAsync<GetCouponListRequest, Result>(CMSAPIUrlConfig.Order_Coupon_Export, request);
            return Json(result);
        }
    }
}
