using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Distribution;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 分销员
    /// </summary>
    public class DistributerController : BaseController
    {
        #region 分销员
        /// <summary>
        /// 分销员首页
        /// </summary>
        /// <param name="daid">可不填</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributerList)]
        public ActionResult Index()
        {
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true);
            var shopRes = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);
            ViewBag.Shops = shopRes.Data;

            return View();
        }

        /// <summary>
        /// 分销列表
        /// </summary>
        [CheckPermission(PermissionType.DistributerList)]
        public ActionResult ListView(DistributerListRequest request)
        {
            var result = CMSAPIClient._client.Post<DistributerListRequest, Result<DistributerListResponse>>(CMSAPIUrlConfig.DistributerList, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)result.Data.TotalCount, "getList({0})");

                ViewBag.pager = pager;
                ViewBag.Models = result.Data.Distributers;
                ViewBag.sf = result.Data.sf;
                ViewBag.sd = result.Data.sd;

                return View(result.Data);
            }
        }

        /// <summary>
        /// 分销员导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributerList)]
        public async Task<JsonResult> Export(DistributerListRequest search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<DistributerListRequest, Result>(CMSAPIUrlConfig.DistributerExport, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region 分销员- 用户列表

        /// <summary>
        /// 用户列表首页
        /// </summary>
        /// <param name="distributerNo">必填</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributerList)]
        public ActionResult DCIndex(string distributerNo)
        {
            ViewBag.DistributerNo = distributerNo;
            return View();
        }

        /// <summary>
        /// 用户列表
        /// </summary>
        [CheckPermission(PermissionType.DistributerList)]
        public ActionResult DCListView(DisCustomerRequest request)
        {
            var result = CMSAPIClient._client.Post<DisCustomerRequest, Result<DisCustomerResponse>>(CMSAPIUrlConfig.DisCustomerList, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)result.Data.TotalCount, "getList({0})");

                ViewBag.pager = pager;
                ViewBag.Models = result.Data.DisCustomers;

                return View(result.Data);
            }
        }

        /// <summary>
        /// 用户列表导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributerList)]
        public async Task<JsonResult> DCExport(DisCustomerRequest search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<DisCustomerRequest, Result>(CMSAPIUrlConfig.DisCustomerExport, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        /// <summary>
        /// 分销员解绑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DoUnbind(long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<DistributerUnbindRequest, Result>(CMSAPIUrlConfig.DisUnbind, new DistributerUnbindRequest
                {
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = result.Message });
                }
                else
                {
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
    }
}
