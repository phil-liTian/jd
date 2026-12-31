using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商铺报表
    /// </summary>
    
    public class ShopReportController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.OrderShopReport)]
        public ActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        public ActionResult OrderStatusReport(ShopReportSearch model)
        {
            try
            {
                model.MallID = MallID;
                var viewModel = new ShopReportModel();
                var result = CMSAPIClient._client.Post<ShopReportSearch, Result<ShopReportDomain>>(CMSAPIUrlConfig.Report_ShopOrderStatusReport, model);
                if (result.Code == CodeEnum.Success)
                {
                    var data = new List<dynamic>();
                    foreach (var report in result.Data.OrderStatusReports)
                    {
                        data.Add(new { name = report.Name, y = report.Rate });
                    }
                    return Json(new { report = data });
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
        /// 订单列表查询
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ActionResult OrderProductReport(ShopReportSearch model)
        {
            try
            {
                model.MallID = MallID;
                var viewModel = new ShopReportModel();
                var result = CMSAPIClient._client.Post<ShopReportSearch, Result<ShopReportDomain>>(CMSAPIUrlConfig.Report_ShopProductReport, model);
                if (result.Code == CodeEnum.Success)
                {
                    var data = new List<List<dynamic>>();
                    foreach (var report in result.Data.ProductReports)
                    {
                        var arr = new List<dynamic>();
                        arr.Add(report.Name);
                        arr.Add(report.Quantity);
                        data.Add(arr);
                    }
                    return Json(new { report = data });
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
        /// 数据列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ActionResult OrderStatusDatas(ShopReportSearch model)
        {
            try
            {
                model.MallID=MallID;
                var viewModel = new ShopReportModel();
                var result = CMSAPIClient._client.Post<ShopReportSearch, Result<ShopReportDomain>>(CMSAPIUrlConfig.Report_ShopOrderStatusReport, model);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.ShopReportDomain = result.Data;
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
        /// 数据列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ActionResult OrderProductDatas(ShopReportSearch model)
        {
            try
            {
                model.MallID = MallID;
                var viewModel = new ShopReportModel();
                var result = CMSAPIClient._client.Post<ShopReportSearch, Result<ShopReportDomain>>(CMSAPIUrlConfig.Report_ShopProductReport, model);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.ShopReportDomain = result.Data;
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
    }
}