using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity.Agreement;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class MallAgreementController : BaseController
    {
        [CheckPermission(PermissionType.MallAgreenmentConfig)]
        public ActionResult Config()
        {
            ViewBag.MallId = this.Identity.MallID;
            ViewBag.mallName = this.Identity.MallName;
            return View();
        }
        /// <summary>
        /// 获取商场的商户协议
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.MallAgreenmentConfig)]
        public ActionResult GetInfo()
        {
            var result = CMSAPIClient._client.Get<Result<MallAgreement>>(CMSAPIUrlConfig.AmInfo_Get + "?mallId=" + this.Identity.MallID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 保存商户协议
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallAgreenmentConfig)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Save(MallAgreement model)
        {
            model.MallID = this.Identity.MallID;
            var result = CMSAPIClient._client.Post<MallAgreement, Result<long>>(CMSAPIUrlConfig.AmInfo_Save, model);
            return Json(result);
        }

        [HttpPost]
        public ActionResult SetRecord()
        {
            MallAgreement model = new MallAgreement();
            model.MallID = this.Identity.MallID;
            model.Records = new List<ShopRecord>();
            model.Records.Add(new ShopRecord
            {
                ShopId = this.Identity.ShopID
            });
            var result = CMSAPIClient._client.Post<MallAgreement, Result<MallAgreement>>(CMSAPIUrlConfig.AmshopRecord_Save, model);
            return Json(result);
        }

    }
}