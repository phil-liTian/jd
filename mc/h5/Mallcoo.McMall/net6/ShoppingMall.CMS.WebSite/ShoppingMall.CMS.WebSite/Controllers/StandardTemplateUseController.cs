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
    /// App模板
    /// </summary>
    [Obsolete]
    public class StandardTemplateUseController : BaseController
    {
        //[CheckPermission(PermissionType.StandardTemplateUseList)]
        //public ActionResult Index()
        //{
        //    var model = new StandardTemplateUseSearch()
        //    {
        //        MallID = this.MallID,
        //        ShopID = this.ShopID
        //    };
        //    var result = CMSAPIClient._client.Post<StandardTemplateUseSearch, Result<StandardTemplateUseDomain>>(CMSAPIUrlConfig.StandardTemplateUse_Search, model);
        //    if (this.ShopID > 0)
        //    {
        //        result.Data.StandardTemplateUses = result.Data.StandardTemplateUses.Where(r => r.ShopID > 0).ToList();
        //    }
        //    else
        //    {
        //        result.Data.StandardTemplateUses = result.Data.StandardTemplateUses.Where(r => r.ShopID == 0).ToList();
        //    }
        //    return View(result.Data);
        //}

        //[CheckPermission(PermissionType.StandardTemplateUseEdit)]
        //public ActionResult Add()
        //{
        //    return View();
        //}

        //[HttpPost]
        //[ValidateInput(false)]
        //[CheckPermission(PermissionType.StandardTemplateUseEdit)]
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

        //[CheckPermission(PermissionType.StandardTemplateUseEdit)]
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


        //[CheckPermission(PermissionType.StandardTemplateUseList)]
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

        //[HttpPost]
        //[ValidateInput(false)]
        //[CheckPermission(PermissionType.StandardTemplateUseEdit)]
        //public ActionResult Save(StandardTemplateUseAddUpadte model)
        //{
        //    try
        //    {
        //        if (model.Tag == "datadbid")
        //        {
        //            model.Tag = "";
        //        }
        //        var result = CMSAPIClient._client.Post<StandardTemplateUseAddUpadte, Result<StandardTemplateUseAddUpadte>>(CMSAPIUrlConfig.StandardTemplateUse_AddUpdate, model);
        //        if (result.Code == CodeEnum.Success)
        //        {
        //            return Content(result.Data.Html);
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

        //[HttpPost]
        //[CheckPermission(PermissionType.StandardTemplateUseDelete)]
        //public ActionResult Delete(StandardTemplateUseDelete model)
        //{
        //    try
        //    {
        //        var result = CMSAPIClient._client.Post<StandardTemplateUseDelete, Result>(CMSAPIUrlConfig.StandardTemplateUse_Delete, model);
        //        if (result.Code == CodeEnum.Success)
        //        {
        //            return Json(new { });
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