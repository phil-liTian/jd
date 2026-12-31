using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class StandardTemplateUseController : BaseApiController
    {
        ///// <summary>
        ///// App模板编辑
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.StandardTemplateUseEdit)]
        //[HttpPost]
        //[CheckUltraVires]
        //public Result AddUpdate(StandardTemplateUseAddUpadte entity)
        //{
        //    var result = StandardTemplateUseBusiness.GetInstance.AddUpdate(entity, this.CurrentCMSUser);
        //    return result;
        //}

        ///// <summary>
        ///// App模板列表
        ///// </summary>
        ///// <param name="search"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[CheckPermission(PermissionType.StandardTemplateUseList)]
        //[CheckUltraVires]
        //public Result Search(StandardTemplateUseSearch search)
        //{
        //    var result = StandardTemplateUseBusiness.GetInstance.Search(search);
        //    return result;
        //}

        ///// <summary>
        ///// App模板删除
        ///// </summary>
        ///// <param name="delete"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.StandardTemplateUseDelete)]
        //[HttpPost]
        //public Result StandardTemplateUseDelete(StandardTemplateUseDelete delete)
        //{
        //    var result = StandardTemplateUseBusiness.GetInstance.Delete(delete.Tag);
        //    return result;
        //}


    }
}