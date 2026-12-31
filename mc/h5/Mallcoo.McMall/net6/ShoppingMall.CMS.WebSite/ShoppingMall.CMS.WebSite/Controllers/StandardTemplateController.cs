using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 基础模板
    /// </summary>
    [Obsolete]
    public class StandardTemplateController : BaseController
    {
        //[CheckPermission(PermissionType.StandardTemplateList)]
        //public ActionResult Index()
        //{
        //    return View();
        //}

        //[CheckPermission(PermissionType.StandardTemplateEdit)]
        //public ActionResult Add()
        //{
        //    return View();
        //}

        //[HttpPost]
        //[ValidateInput(false)]
        //[CheckPermission(PermissionType.StandardTemplateEdit)]
        //public ActionResult AddUpdate(StandardTemplate entity)
        //{
        //    try
        //    {
        //        var result = CMSAPIClient._client.Post<StandardTemplate, Result>(CMSAPIUrlConfig.StandardTemplate_AddUpdate, entity);
        //        if (result.Code == CodeEnum.Success)
        //        {
        //            return Json(new { });
        //        }
        //        else
        //        {
        //            throw result.Throw();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { AlertMessage = ex.Message });
        //    }
        //}
        
        //[CheckPermission(PermissionType.StandardTemplateEdit)]
        //public ActionResult Update(long id)
        //{
        //    var result = CMSAPIClient._client.Get<Result<StandardTemplate>>(string.Format(CMSAPIUrlConfig.StandardTemplate_Get, id));
        //    if (result.Code == CodeEnum.Success)
        //    {
        //        return View(result.Data);
        //    }
        //    else
        //    {
        //        throw result.Throw();
        //    }
        //}


        //[CheckPermission(PermissionType.StandardTemplateList)]
        //public ActionResult StandardTemplates(StandardTemplateSearch model)
        //{
        //    try
        //    {
        //        var result = CMSAPIClient._client.Post<StandardTemplateSearch, Result<StandardTemplateDomain>>(CMSAPIUrlConfig.StandardTemplate_Search, model);
        //        if (result.Code == CodeEnum.Success)
        //        {
        //            var viewModel = new StandardTemplateModel();
        //            viewModel.StandardTemplates = result.Data.StandardTemplates;
        //            viewModel.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.Count, "getList({0})");
        //            return View(viewModel);
        //        }
        //        else
        //        {
        //            throw result.Exception;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { AlertMessage = ex.Message });
        //    }
        //}
    }
}