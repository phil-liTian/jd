using Mc.Mall.Service.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.WebSite.Filters;

namespace ShoppingMall.CMS.WebSite.Controllers
{

    /// <summary>
    /// 资质管理
    /// </summary>
    public class QualifyConfigController : BaseController
    {
        /// <summary>
        /// 商场资质
        /// </summary>
        /// <returns></returns>
        public ActionResult MallQualify()
        {
            ViewBag.MallID = MallID;
            ViewBag.ShopID = 0;
            ViewBag.IsShop = false;
            return View("Qualify");
        }

        /// <summary>
        /// 商户资质
        /// </summary>
        /// <returns></returns>
        public ActionResult ShopQualify()
        {
            ViewBag.MallID = MallID;
            ViewBag.ShopID = ShopID;
            ViewBag.IsShop = true;
            return View("Qualify");
        }

        /// <summary>
        /// 资质
        /// </summary>
        /// <returns></returns>
        public ActionResult Qualify()
        {
            return View();
        }

        /// <summary>
        /// 获取资质配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetQualify(GetQualifyConfigRequest request)
        {
            request.Type = Enum.QualifyType.Mall_Licence;
            if (request.ShopId > 0)
            {
                request.Type = Enum.QualifyType.Shop_Licence;
            }
            var result = CMSAPIClient._client.Post<GetQualifyConfigRequest, Result<GetQualifyConfigDto>>(CMSAPIUrlConfig.Qualify_Get, request);

            return Json(result);
        }

        /// <summary>
        /// 保存资质
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public JsonResult SaveQualify(SaveQualifyRequest request)
        {
            request.Type = Enum.QualifyType.Mall_Licence;
            if (request.ShopId > 0)
            {
                request.Type = Enum.QualifyType.Shop_Licence;
            }
            var result = CMSAPIClient._client.Post<SaveQualifyRequest, Result>(CMSAPIUrlConfig.Qualify_Save, request);

            return Json(result);
        }
    }
}