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
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场交易趋势报表
    /// </summary>
    [CheckMaintBatch(ProdCode, TiktokProdCode)]
    public class MallTradeReportController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        public ActionResult Index()
        {
            return View();
        }



        /// <summary>
        /// 商场交易趋势数据列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        public ActionResult TradeReport(ShopReportSearch model)
        {
            try
            {
                var viewModel = new ShopReportModel();
                var result = CMSAPIClient._client.Post<ShopReportSearch, Result<ShopReportDomain>>(CMSAPIUrlConfig.Report_MallTradeReport, model);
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
                    var percents = result.Data.OrderTradeReport.Percents;
                    var amounts = result.Data.OrderTradeReport.Amounts;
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
                    series1.Add(new
                    {
                        name = "付款金额",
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

        /// <summary>
        /// 商场交易趋势数据列表excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.OrderExport)]
        public async Task<ActionResult> TradeReportExport(ShopReportSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<ShopReportSearch, Result>(CMSAPIUrlConfig.Report_MallTradeReportExport, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}