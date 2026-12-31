using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ShopMessageConfigController : BaseController
    {
        [CheckPermission(PermissionType.ShopMessageConfig)]
        public ActionResult Index()
        {
            ViewBag.MallID = this.MallID;
            ViewBag.ShopID = this.ShopID;
            return View();
        }

        /// <summary>
        /// 获取实体
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopMessageConfig)]
        [HttpGet]
        public ActionResult Get()
        {
            Result<ShopMessageConfig> result = CMSAPIClient._client.Get<Result<ShopMessageConfig>>(CMSAPIUrlConfig.ShopMessageConfig_Get + "?mallId=" + this.Identity.MallID + "&shopId=" + this.Identity.ShopID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        /// <summary>
        /// 保存对象
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopMessageConfig)]
        [HttpPost]
        public ActionResult Save(ShopMessageConfig m)
        {
            Result<long> result = CMSAPIClient._client.Post<ShopMessageConfig, Result<long>>(CMSAPIUrlConfig.ShopMessageConfig_AddUpdate + "?mallId=" + this.Identity.MallID + "&shopId=" + this.Identity.ShopID,m);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}