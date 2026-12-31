using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    //[Obsolete]
    //public class PhotoManageController : BaseController
    //{

    //    /// <summary>
    //    /// 图片管理 只有内部研发人员使用  不对外开放 
    //    /// </summary>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.MallConfigEdit)]
    //    public ActionResult Index(long id = 0)
    //    {
    //        if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
    //        {
    //            return View("暂无权限");
    //        }
    //        ViewBag.Id = id;
    //        Photo photo = null;
    //        if (id > 0)
    //        {
    //            photo = CMSAPIClient._client.Get<Result<Photo>>(CMSAPIUrlConfig.Photo_Get + "?id=" + id).Data;
    //        }
    //        ViewBag.Photo = photo;
    //        return View();
    //    }

    //    /// <summary>
    //    /// 数据保存
    //    /// </summary>
    //    /// <param name="m"></param>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.MallConfigEdit)]
    //    public JsonResult Save(Photo m)
    //    {
    //        var result = new Result();
    //        if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
    //        {
    //            result.SetException(new Exception("暂无权限"));
    //            return Json(result);
    //        }
    //        result = CMSAPIClient._client.Post<Photo, Result>(CMSAPIUrlConfig.Photo_Save, m);
    //        return Json(result);
    //    }

    //    /// <summary>
    //    /// 删除
    //    /// </summary>
    //    /// <param name="id"></param>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.MallConfigEdit)]
    //    public JsonResult Delete(long id)
    //    {
    //        var result = new Result();
    //        if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
    //        {
    //            result.SetException(new Exception("暂无权限"));
    //            return Json(result);
    //        }
    //        result = CMSAPIClient._client.Get<Result>(CMSAPIUrlConfig.Photo_Del + "?id=" + id);
    //        return Json(result);
    //    }
    //}
}