using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.Entity.XGCoupon;
using ShoppingMall.CMS.BusinessModel.XGCoupon;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Filters;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using ShoppingMall.Entity;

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
        public JsonResult GetList(GetXGCouponPutInRequest request)
        {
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
                var result = await CMSAPIClient._client.PostAsync<object, Result>(CMSAPIUrlConfig.XGCoupon_Export + "?id=" + id, new object());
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
                var result = await CMSAPIClient._client.PostAsync<object, Result>(CMSAPIUrlConfig.XGCoupon_ConfirmPutIn + "?id=" + id, new object());
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region 协议配置

        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<JsonResult> Agreement(ThirdApiType type = ThirdApiType.XiGuaCoupon)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<object, Result<ThirdAgreement>>(CMSAPIUrlConfig.ThirdAgreement_Get + "?type=" + ((int)type), new object());
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        [ValidateInput(false)]
        public async Task<JsonResult> SaveAgreement(ThirdAgreement agreement)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<ThirdAgreement, Result>(CMSAPIUrlConfig.ThirdAgreement_Save, agreement);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region 商场配置

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<JsonResult> GetXiGuaConfigList()
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<object, Result<List<GetXiGuaCouponConfigDto>>>(CMSAPIUrlConfig.ThirdSecretKey_GetXGConfig, new object());
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<JsonResult> SaveXiGuaConfig(XiGuaCouponConfig config)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<XiGuaCouponConfig, Result>(CMSAPIUrlConfig.ThirdSecretKey_SaveXGConfig, config);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #endregion
    }
}