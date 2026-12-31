using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public ActionResult Index()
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

            return View();
        }

        /// <summary>
        /// 商户首页（良食局）
        /// </summary>
        /// <returns></returns>
        //public ActionResult IndexForShop()
        //{
        //    #region 滚屏
        //    var resFocusPhoto = HomeClient.GetFocusPhoto(Enum.FocusPhotosType.Index);
        //    if (resFocusPhoto.Code == CodeEnum.Success)
        //    {
        //        if (resFocusPhoto.Data != null)
        //        {
        //            ViewBag.FocusPhotoList = resFocusPhoto.Data.PhotoInfoList;
        //        }
        //    }
        //    #endregion

        //    #region 首页模板
        //    var resTemplateList = HomeClient.GetTemplateList();
        //    if (resTemplateList.Code == CodeEnum.Success)
        //    {
        //        if (resTemplateList.Data != null)
        //        {
        //            ViewBag.TemplateList = resTemplateList.Data;
        //        }
        //    }
        //    #endregion
        //    return View();
        //}
    }
}
