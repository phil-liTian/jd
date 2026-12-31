using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class MpVersionFuncController : BaseController
    {
        //[Obsolete]
        //public JsonResult SetMpVersionFunc(string mallIDs, MpFuncEnum mpFunc)
        //{       
        //    if ( mpFunc == 0 || string.IsNullOrEmpty(mallIDs)) {
        //        return Json("参数不正确");
        //    }
        //    var dict = new Dictionary<string, string>();
        //    dict.Add("mpFunc", (int)mpFunc+"");
        //    dict.Add("mallIDsStr", mallIDs);
        //    var result = CMSAPIClient._client.Get<Result>(CMSAPIUrlConfig.MpVersionFunc_Add, dict);
        //    return Json(result);
        //}
    }
}