using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 酒窖相关接口
    /// </summary>
    public class WineCellarController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermissions(PermissionType.WineCellarList, PermissionType.JiuCustom)]
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.WineCellarList, PermissionType.JiuCustom)]
        public ActionResult ListView(GetWineCellarListRequest search)
        {
            try
            {
                var result = CMSAPIClient._client.Post<GetWineCellarListRequest, Result<GetWineCellarListResponse>>(CMSAPIUrlConfig.Custom_WineCellarList, search);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.Models = result.Data.WineCellars;
                    ViewBag.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.TotalCount, "getList({0})");
                    return View();
                }
                else
                {
                    return Json(new { success = false, err = "查询失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = "查询失败" });
            }
        }

        /// <summary>
        /// 明细
        /// </summary>
        [CheckPermissions(PermissionType.WineCellarDetail, PermissionType.JiuCustom)]
        public ActionResult Detail(long id)
        {
            var api = string.Format(CMSAPIUrlConfig.Custom_WineCellarDetail, id);
            var result = CMSAPIClient._client.Get<Result<GetWineCellarGetDetailResponse>>(api);

            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                return View(result.Data);
            }
        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomExport, PermissionType.JiuCustom)]
        public async Task<JsonResult> Export(GetWineCellarListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GetWineCellarListRequest, Result>(CMSAPIUrlConfig.Custom_WineCellarExport, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}