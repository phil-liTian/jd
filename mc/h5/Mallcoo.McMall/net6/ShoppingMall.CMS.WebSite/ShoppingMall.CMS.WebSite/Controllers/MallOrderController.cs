using Mall.Entity;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Util;
using System.Threading.Tasks;
using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel.Request;
using Mc.Mall.Service.ContractModel;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场订单
    /// </summary>
    public class MallOrderController : BaseController
    {
        /// <summary>
        ///  首页
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.OrderMallList)]
        public ActionResult Index(string groupOrderNo = "",string disOrderNo="")
        {
            var api = string.Format(CMSAPIUrlConfig.MallShop_GetECShops, this.MallID);
            var result = CMSAPIClient._client.Get<Result<List<ShopInfoModel>>>(api);
            var model = new OrderIndexModel();
            model.Shops = result.Data;

            ViewBag.GroupOrderNo = groupOrderNo;
            ViewBag.DisOrderNo = disOrderNo;
            //ViewBag.MaintDesc = GetMallMaint(MallID, ProdCode);
            return View(model);
        }

        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallList)]
        public ActionResult Orders(OrderSearch model)
        {
            try
            {
                var viewModel = new OrdersModel();
                var result = CMSAPIClient._client.Post<OrderSearch, Result<OrderDomain>>(CMSAPIUrlConfig.Order_Search, model);
               
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.OrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.OrderCount, "Order.getOrderList({0})");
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

        /// <summary>
        /// 集团订单导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderGroupExport)]
        public ActionResult Export()
        {
            return View();

        }

        [HttpPost]
        [CheckPermission(PermissionType.OrderExport)]
        public async Task<JsonResult> Export(long? ShopID, long? MallID, DateTime? StartTime, DateTime? EndTime, int ReturnOrderStatus, string OrderNo, int? isPCL, bool isGroup = false)
        {
            try
            {
                var model = new ReturnOrderSearch()
                {
                    EndTime = EndTime,
                    ReturnOrderStatus = ReturnOrderStatus,
                    OrderNo = OrderNo,
                    ShopID = ShopID.HasValue ? ShopID.Value : 0,
                    MallID = MallID.HasValue ? MallID.Value : 0,
                    IsPCL = isPCL.HasValue ? isPCL.Value : 0,
                    StartTime = StartTime,
                    IsGroup = isGroup
                };
                var result = await CMSAPIClient._client.PostAsync<ReturnOrderSearch, Result>(CMSAPIUrlConfig.ReturnOrder_Export, model);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [CheckPermission(PermissionType.OrderExport)]
        public async Task<JsonResult> OrderDaybookExport(OrderDaybookExportRequest request) {

            try
            {
                var result = await CMSAPIClient._client.PostAsync<OrderDaybookExportRequest, Result>(CMSAPIUrlConfig.Order_DayBookExport, request);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}