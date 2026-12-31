using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Fulu;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 第三方接口秘钥
    /// </summary>
    public class ThirdSecretKeyController : BaseController
    {
        // GET: ThirdSecretKey
        [CheckPermission(PermissionType.DevelopOperate)]
        public ActionResult Index()
        {
            return View();
        }

        // GET: ThirdSecretKey
        [CheckPermission(PermissionType.DevelopOperate)]
        public ActionResult FuLuConfig()
        {
            return View();
        }

        /// <summary>
        /// 获取接口秘钥
        /// </summary>
        /// <param name="apiType"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public JsonResult Get(ThirdApiType apiType)
        {
            var url = CMSAPIUrlConfig.ThirdSecretKey_Get + "?apiType=" + apiType;
            var result = CMSAPIClient._client.Post<object, Result<ThirdSecretKey>>(url, null);
            return Json(result);
        }

        /// <summary>
        /// 保存接口秘钥
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public JsonResult Save(ThirdSecretKey entity)
        {
            var result = CMSAPIClient._client.Post<ThirdSecretKey, Result>(CMSAPIUrlConfig.ThirdSecretKey_Save, entity);
            return Json(result);
        }

        /// <summary>
        /// 保存福禄配置
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public JsonResult SaveFuluConfig(FuluAccountConfig entity)
        {
            var result = CMSAPIClient._client.Post<FuluAccountConfig, Result>(CMSAPIUrlConfig.ThirdSecretKey_SaveFuluConfig, entity);
            return Json(result);
        }
    }
}