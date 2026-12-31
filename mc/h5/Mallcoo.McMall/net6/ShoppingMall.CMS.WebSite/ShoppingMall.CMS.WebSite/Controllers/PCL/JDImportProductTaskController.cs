using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// JD商品导入任务表页面
    /// </summary>
    public class JDImportProductTaskController : BaseController
    {
        /// <summary>
        ///  首页-查询
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JD_ProductImport)]
        public ActionResult Index()
        {
            var findWareGroupsUrl = string.Format(CMSAPIUrlConfig.JD_FindWareGroups, 1, 20);
            var result = CMSAPIClient._client.Post<Result<List<FindWareGroupsResponse>>>(findWareGroupsUrl, new Dictionary<string, string>());

            if (result.Code == CodeEnum.Success)
            {
                ViewBag.JDGroups = result.Data;
            }

            return View();
        }
        /// <summary>
        /// 渠道列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JD_ProductImport)]
        public ActionResult ListView(JDProductImportTaskSearch model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<JDProductImportTaskSearch, Result<JDProductImportTaskDomain>>(CMSAPIUrlConfig.JD_SearchImportJDProductTask, model);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageNo, model.PageSize, result.Data.Count, "searchJDProductImpoartTask({0})");
                    return View(result.Data);
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }        

        /// <summary>
        /// 导入JD商品，重试
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JD_ProductImport)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ImportRetry(string taskID)
        {
            try
            {
                var importRetryurl = string.Format(CMSAPIUrlConfig.JD_ImportRetry, taskID);
                var result = CMSAPIClient._client.Post<Result<FindSkusByGroupCodeResponse>>(importRetryurl, new Dictionary<string, string>());
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Throw();
                }
                else
                {
                    return Json(new { });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 获取JD导入任务记录
        /// </summary>
        /// <param name="taskID"></param>
        /// <returns></returns>
        public JsonResult GetJDImportTask(string taskId)
        {
            var api = string.Format(CMSAPIUrlConfig.JD_GetOneImportTask, taskId);
            var result = CMSAPIClient._client.Get<Result<JDProductImportTask>>(api);
            
            if (result.Code == CodeEnum.Success)
            {
                return Json(new { model = result.Data });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }
    }
}