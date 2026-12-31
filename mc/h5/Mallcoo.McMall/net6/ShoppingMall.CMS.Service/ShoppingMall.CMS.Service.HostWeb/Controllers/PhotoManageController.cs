using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 图库管理
    /// </summary>
    public class PhotoManageController : BaseApiController
    {

        ///// <summary>
        ///// 获取Photo 数据
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpGet]
        //[CheckPermission(PermissionType.MallShopConfig)]
        //public Result<Photo> GetById([FromRouteAndQuery] long id) {
        //    var result = new Result<Photo>();
        //    result.Data = PhotoBusiness.GetInstance.GetById(id);
        //    return result;
        //}

        ///// <summary>
        ///// 保存Photo 数据
        ///// </summary>
        ///// <param name="photo"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[CheckPermission(PermissionType.MallShopConfig)]
        //public Result AddOrUpdate(Photo photo) {
        //    var result = new Result();
        //    if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser) {
        //        result.SetException(new Exception("不予许操作"));
        //        return result;
        //    }
        //    try
        //    {
        //        PhotoBusiness.GetInstance.AddOrUpdate(photo);
        //    }
        //    catch (Exception e)
        //    {
        //        result.SetException(e);
        //    }
          
        //    return result;
        //}

        ///// <summary>
        ///// 删除数据
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpGet]
        //[CheckPermission(PermissionType.MallShopConfig)]
        //public Result DelById([FromRouteAndQuery] long id) {
        //    var result = new Result();
        //    if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
        //    {
        //        result.SetException(new Exception("不予许操作"));
        //        return result;
        //    }
        //    try
        //    {
        //        PhotoBusiness.GetInstance.DelById(id);
        //    }
        //    catch (Exception e)
        //    {
        //        result.SetException(e);
        //    }

        //    return result;
        //}
    }
}
