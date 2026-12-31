using ShoppingMall.ClientApp.Code;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Areas.Lsj.Controllers
{
    public class HomeController : WebSite.Controllers.BaseController
    {
        /// <summary>
        /// 商户首页
        /// </summary>
        /// <returns></returns>
        public ActionResult IndexForShop()
        {
            #region 滚屏
            var resFocusPhoto = HomeClient.GetFocusPhoto(Enum.FocusPhotosType.Index);
            if (resFocusPhoto.Code == CodeEnum.Success)
            {
                if (resFocusPhoto.Data != null)
                {
                    ViewBag.FocusPhotoList = resFocusPhoto.Data.PhotoInfoList;
                }
            }
            #endregion

            #region 首页模板
            var resTemplateList = HomeClient.GetTemplateList();
            if (resTemplateList.Code == CodeEnum.Success)
            {
                if (resTemplateList.Data != null)
                {
                    ViewBag.TemplateList = resTemplateList.Data;
                }
            }
            #endregion
            return View();
        }
    }
}
