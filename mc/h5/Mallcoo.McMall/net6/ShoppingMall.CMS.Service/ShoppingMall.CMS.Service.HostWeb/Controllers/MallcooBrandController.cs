using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    ///  MallcooBrand接口
    /// </summary>
    public class MallcooBrandController : BaseApiController
    {
        ///// <summary>
        ///// 条件查询
        ///// </summary>
        ///// <param name="search"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[CheckPermissions]
        //public Result Search(MallcooBrandSearch search)
        //{
        //    return MallcooBrandBusiness.GetInstance.GetSuggests(search);
        //}


        ///// <summary>
        ///// 根据ID查询
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions]
        //public Result Get([FromRouteAndQuery] long id)
        //{
        //    return MallcooBrandBusiness.GetInstance.Get(id);
        //}
    }
}