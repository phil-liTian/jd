using Mallcoo.PMS.Client;
using Mc.Mall.Service.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Report;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{

    [CheckMaintBatch(ProdCode, TiktokProdCode)]
    public class OrderStatisticsController : BaseController
    {
        #region 商场层
        [CheckPermission(PermissionType.OrderMallReport)]
        public ActionResult Index()
        {
            var api = string.Format(CMSAPIUrlConfig.MallShop_GetShopsByLocal, this.MallID);
            var result = CMSAPIClient._client.Get<Result<List<ShopInfoModel>>>(api);
            ViewBag.Shops = result.Data;
            ViewBag.MallID = MallID;
            return View();
        }

        [CheckPermission(PermissionType.OrderMallReport)]
        public ActionResult List(OrderStatisticsRequest request)
        {

            var result = CMSAPIClient._client.Post<OrderStatisticsRequest, Result<OrderStatisticsResponse>> (CMSAPIUrlConfig.OrderStatistics_Search, request);
            var page = new Pager().GetJumperForAjax(request.pageIndex, request.pageSize, (int)result.Data.Count, "list.getList({0})");
            ViewBag.viewModel = result.Data.PageList;
            ViewBag.totalData = result.Data.TotalData;
            ViewBag.page = page;
            return View();

        }


        /// <summary>
        /// 订单统计导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        [HttpPost]
        public async Task<JsonResult> Export(OrderStatisticsRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderStatisticsRequest, Result>(CMSAPIUrlConfig.MallShop_OrderStatisticsToExcel, request);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region 商户层
        [CheckPermission(PermissionType.OrderShopReport)]
        public ActionResult Shop()
        {
            ViewBag.ShopID = ShopID;
            ViewBag.MallID = MallID;
            return View();
        }

        [CheckPermission(PermissionType.OrderShopReport)]
        public ActionResult ListForShop(OrderStatisticsRequest request)
        {
            if (request.shopId == 0) {
                throw new Exception("页面参数不正确");
            }
            var result = CMSAPIClient._client.Post<OrderStatisticsRequest, Result<OrderStatisticsResponse>>(CMSAPIUrlConfig.OrderStatistics_SearchForShop, request);
            if (result.Code == CodeEnum.Success)
            {
                //var page = new Pager().GetJumperForAjax(request.pageIndex, request.pageSize, result.Data.Count, "list.getList({0})");
                ViewBag.viewModel = result.Data.PageList; ;
                //ViewBag.page = page;
                return View();
            }
            else
            {
                throw result.Exception;
            }

        }


        /// <summary>
        /// 订单统计导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        [HttpPost]
        public async Task<JsonResult> ExportForShop(OrderStatisticsRequest request)
        {
            try
            {
                if (request.shopId == 0)
                {
                    throw new Exception("页面参数不正确");
                }
                var result = await CMSAPIClient._client.PostAsync<OrderStatisticsRequest, Result>(CMSAPIUrlConfig.MallShop_OrderStatisticsToExcelForShop, request);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}