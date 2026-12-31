using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 下载中心
    /// </summary>
    public class DownLoadCenterController : BaseController
    {
        public ActionResult Index()
        {
            return View();
        }

        [CheckPermission(PermissionType.DownLoadCenter)]
        public ActionResult ListView(DownLoadReqeust search)
        {
            try
            {
                var viewModel = new DownLoadCenterModel();
                var result = CMSAPIClient._client.Post<DownLoadReqeust, Result<DownLoadDomin>>(CMSAPIUrlConfig.DownLoadCenter_Search, search);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.DownLoadDomin = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.Count, "getDownLoadList({0})");
                    return View(viewModel);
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


        [HttpGet]
        [CheckPermission(PermissionType.DownLoadCenter)]
        public void DownLoadFile(long id)
        {
            string url = string.Format(CMSAPIUrlConfig.DownLoadCenter_GetData, id);
            var result = CMSAPIClient._client.Get<Result<DownLoadItem>>(url);
            if (result.Code == CodeEnum.Success && result.Data != null)
            {
                DownLoadrHelper.DownloadFile(Response, result.Data.DownloadUrl);
            }
        }
    }
}