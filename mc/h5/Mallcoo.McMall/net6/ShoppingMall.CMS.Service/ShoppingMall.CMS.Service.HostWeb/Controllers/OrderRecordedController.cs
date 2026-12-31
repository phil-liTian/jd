using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Enum;
using ShoppingMall.OpenEntity;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class OrderRecordedController : BaseApiController
    {
        //#region 新版海信推送任务列表
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[CheckPermission(PermissionType.PCL_OperateTool)]
        //public Result<List<OrderRecorded>, long> OrListBySearch(PostSalesSearch search)
        //{
        //    return OrderRecordedBusiness.GetInstance.GetList(search);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckPermission(PermissionType.PCL_OperateTool)]
        //public Result Send()
        //{
        //    return OrderRecordedBusiness.GetInstance.Send();
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckPermission(PermissionType.PCL_OperateTool)]
        //public Result SendSingle([FromRouteAndQuery] string id)
        //{
        //    return OrderRecordedBusiness.GetInstance.SendSingle(id);
        //}
        //#endregion

        //#region 2.0良食局推送任务列表
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="search"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[CheckPermission(PermissionType.PCL_OperateTool)]
        //public Result<List<PostSalesTask>, long> OrListBySearch_lsj(PostSalesSearch search)
        //{
        //    return OrderRecordedBusiness.GetInstance.GetList_lsj(search);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckPermission(PermissionType.PCL_OperateTool)]
        //public Result SendSingle_lsj([FromRouteAndQuery] string id)
        //{
        //    return OrderRecordedBusiness.GetInstance.SendSingle_lsj(id);
        //}
        //#endregion
    }
}