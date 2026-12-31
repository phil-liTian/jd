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
    /// 商品订单交易趋势分析
    /// </summary>
    public class ShopTradeReportController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 交易趋势数据列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        public ActionResult TradeReport(ShopReportSearch model)
        {
            try
            {
                model.MallID = MallID;
                var viewModel = new ShopReportModel();
                var result = CMSAPIClient._client.Post<ShopReportSearch, Result<ShopReportDomain>>(CMSAPIUrlConfig.Report_ShopTradeReport, model);
                if (result.Code == CodeEnum.Success)
                {
                    var categories = new List<dynamic>();
                    var series = new List<dynamic>();
                    var series1 = new List<dynamic>();
                    var series2 = new List<dynamic>();
                    foreach (var date in result.Data.OrderTradeReport.Dates)
                    {
                        categories.Add(date);
                    }
             
                    var orders = result.Data.OrderTradeReport.Orders;
                    var payOrders = result.Data.OrderTradeReport.PayOrders;
                    var amounts = result.Data.OrderTradeReport.Amounts;
                    var percents = result.Data.OrderTradeReport.Percents;
                    series.Add(new
                    {
                        name = "下单笔数",
                        data = orders
                    });
                    series.Add(new
                    {
                        name = "付款笔数",
                        data = payOrders
                    });
                    series1.Add(new { 
                        name="支付金额",
                        data = amounts
                    });
                    series2.Add(new
                    {
                        name = "转换率",
                        data = percents
                    });
                    return Json(new { categories = categories, series = series, series1 = series1, series2 = series2 });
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