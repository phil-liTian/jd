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
using Microsoft.AspNetCore.Mvc;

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

        #region 公共商品库
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult PCLIndex(string groupOrderNo)
        {
            var model = new OrderIndexModel();

            if (ViewBag.IsPcl == 1)
            {
                var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);
                model.Malls = resultMalls.Data;
            }

            ViewBag.GroupOrderNo = groupOrderNo;

            return View("Index",model);
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult GroupOrdersPCL(GroupOrderSearch search)
        {
            try
            {
                var viewModel = new GOrdersModel();
                var result = CMSAPIClient._client.Post<GroupOrderSearch, Result<GroupOrderDomain>>(CMSAPIUrlConfig.PCL_GOrder_GetList, search);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.GroupOrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.OrderCount, "GOrder.getGOrderList({0})");
                    return View("GroupOrders", viewModel);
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
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public async Task<JsonResult> PCLExport(GroupOrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GroupOrderSearch, Result>(CMSAPIUrlConfig.PCL_GOrder_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region 集团层

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        public ActionResult GroupIndex(long mgroupId,string groupOrderNo="")
        {
            var model = new OrderIndexModel();

            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Group_Order_GetOpenedMalls+GroupID);
            model.Malls = resultMalls.Data;

            ViewBag.GroupOrderNo = groupOrderNo;

            return View("Index", model);
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckGroup]
        public ActionResult GroupOrdersGroup(GroupOrderSearch search)
        {
            try
            {
                var viewModel = new GOrdersModel();
                var result = CMSAPIClient._client.Post<GroupOrderSearch, Result<GroupOrderDomain>>(CMSAPIUrlConfig.Group_GOrder_GetList, search);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.GroupOrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data.OrderCount, "GOrder.getGOrderList({0})");
                    return View("GroupOrders", viewModel);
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

        #endregion
    }
}