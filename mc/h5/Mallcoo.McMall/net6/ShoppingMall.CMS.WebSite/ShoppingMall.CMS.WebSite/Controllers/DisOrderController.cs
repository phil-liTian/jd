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
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 分销订单
    /// </summary>
    public class DisOrderController : BaseController
    {
        /// <summary>
        /// 分销订单明细首页
        /// </summary>
        /// <param name="id">分销活动ID，可不填</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionOrderList)]
        public ActionResult Index(long id=0)
        {
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID,true, false);
            var shopRes = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);
            ViewBag.Shops = shopRes.Data;
            ViewBag.DAID = id;

            return View();
        }

        /// <summary>
        /// 分销列表
        /// </summary>
        [CheckPermission(PermissionType.DistributionOrderList)]
        public ActionResult ListView(DOrderListRequest request)
        {
            var result = CMSAPIClient._client.Post<DOrderListRequest, Result<DOrderListResponse>>(CMSAPIUrlConfig.DisOrderList, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)result.Data.TotalCount, "getList({0})");

                ViewBag.pager = pager;
                ViewBag.Models = result.Data.DisOrders;
               
                return View(result.Data);
            }
        }

        /// <summary>
        /// 分销订单明细
        /// </summary>
        [CheckPermission(PermissionType.DistributionOrderList)]
        public ActionResult Detail(long id)
        {
            DOrderDetailListRequest request = new DOrderDetailListRequest()
            {
                DOrderID= id,
                MallID=MallID
            };

            var result = CMSAPIClient._client.Post<DOrderDetailListRequest, Result<DOrderDetailListResponse>>(CMSAPIUrlConfig.DisOrderDetail, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                ViewBag.Models = result.Data.DisOrderDetails;

                return View(result.Data);
            }
        }

        /// <summary>
        /// 订单导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributionExport)]
        public async Task<JsonResult> Export(DOrderListRequest search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<DOrderListRequest, Result>(CMSAPIUrlConfig.DisOrderExport, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 佣金发送失败时的重试
        /// </summary>
        /// <param name="dTradeID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionOrderList)]
        [HttpPost]
        public ActionResult ReleaseRetry(long dTradeID,long mallId)
        {
            try
            {
                var releaseRetryurl = string.Format(CMSAPIUrlConfig.DisOrderReleaseRetry, dTradeID)+"&mallId="+ mallId;
                var result = CMSAPIClient._client.Post<Result>(releaseRetryurl, new Dictionary<string, string>());
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Throw();
                }
                else
                {
                    return Json(new { });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }
    }
}
