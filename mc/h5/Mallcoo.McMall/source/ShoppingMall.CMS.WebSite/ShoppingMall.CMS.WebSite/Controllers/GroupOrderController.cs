using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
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
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 拼团订单
    /// </summary>
    public class GroupOrderController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.GroupOrderList)]
        public ActionResult Index(string groupOrderNo)
        {
            var model = new OrderIndexModel();

            if (ViewBag.IsPcl == 1)
            {
                var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);
                model.Malls = resultMalls.Data;
            }

            ViewBag.GroupOrderNo = groupOrderNo;

            return View(model);
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.GroupOrderList)]
        public ActionResult GroupOrders(GroupOrderSearch search)
        {
            try
            {
                var viewModel = new GOrdersModel();
                var result = CMSAPIClient._client.Post<GroupOrderSearch, Result<GroupOrderDomain>>(CMSAPIUrlConfig.GOrder_GetList, search);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.GroupOrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.OrderCount, "GOrder.getGOrderList({0})");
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
        /// 导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.GOrderExport)]
        public async Task<JsonResult> Export(GroupOrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GroupOrderSearch, Result>(CMSAPIUrlConfig.GOrder_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}