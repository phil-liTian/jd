using MallCardHelper;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.Entity.VersionFunc;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using ShoppingMall.CMS.WebSite.Core.APIClient;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class MpVersionFuncController : BaseController
    {
        public JsonResult SetMpVersionFunc(string mallIDs, MpFuncEnum mpFunc)
        {       
            if ( mpFunc == 0 || string.IsNullOrEmpty(mallIDs)) {
                return Json("参数不正确", JsonRequestBehavior.AllowGet);
            }
            var dict = new Dictionary<string, string>();
            dict.Add("mpFunc", (int)mpFunc+"");
            dict.Add("mallIDsStr", mallIDs);
            var result = CMSAPIClient._client.Get<Result>(CMSAPIUrlConfig.MpVersionFunc_Add, dict);
            return Json(result,JsonRequestBehavior.AllowGet);
        }
    }
}