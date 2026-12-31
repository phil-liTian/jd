using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ThirdApiLogController : BaseController
    {
        // GET: ThirdApiLog
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public JsonResult GetList(ThidApiLogRequest request) {
            var result = CMSAPIClient._client.Post<ThidApiLogRequest, PageResult<List<ThirdApiLogDTO>>>(CMSAPIUrlConfig.ThirdApiLog, request);
            return Json(result);
        }
    }
}