using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.Entity.XGCoupon;
using ShoppingMall.CMS.BusinessModel.XGCoupon;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Filters;
using System.Threading.Tasks;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{

    /// <summary>
    /// 西瓜券
    /// </summary>
    public class XiGuaController : BaseController
    {
        /// <summary>
        /// 西瓜券
        /// </summary>
        /// <returns></returns>
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public ActionResult Coupon()
        {
            return View();
        }

        /// <summary>
        /// 获取投放列表
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public JsonResult GetList(GetXGCouponPutInRequest request) {
            var res = CMSAPIClient._client.Post<GetXGCouponPutInRequest, Page<XGCouponPutIn>>(CMSAPIUrlConfig.XGCoupon_GetList, request);
            return Json(res);
        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<JsonResult> Export(long id)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<object, Result>(CMSAPIUrlConfig.XGCoupon_Export+"?id="+id, new object());
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 确认投放
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<JsonResult> ConfirmPutIn(long id)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<object, Result>(CMSAPIUrlConfig.XGCoupon_ConfirmPutIn + "?id="+id, new object());
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}