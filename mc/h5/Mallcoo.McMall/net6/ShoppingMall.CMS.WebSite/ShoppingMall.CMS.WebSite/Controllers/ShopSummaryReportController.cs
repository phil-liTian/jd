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
    /// 订单概况
    /// </summary>
    public class ShopSummaryReportController :BaseController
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
        /// 商铺订单概况报表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        public ActionResult OrderDatas(ShopReportSearch model)
        {
            try
            {
                var viewModel = new ShopReportModel();
                var result = CMSAPIClient._client.Post<ShopReportSearch, Result<ShopReportDomain>>(CMSAPIUrlConfig.Report_ShopOrderReport, model);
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