using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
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
    /// 商铺退单列表
    /// </summary>

    public class MallReturnOrderController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.ReturnOrderList)]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 退单数据
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.ReturnOrderList)]
        public ActionResult ReturnOrders(ReturnOrderSearch search)
        {
            try
            {
                var viewModel = new ReturnOrdersModel();
                var result = CMSAPIClient._client.Post<ReturnOrderSearch, Result<ReturnOrderDomain>>(CMSAPIUrlConfig.ReturnOrder_Search, search);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.ReturnOrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.ReturnOrderCount, "Order.getOrderList({0})");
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
        /// 退款审批通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isForce">是否强制退款</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcessMall)]
        public ActionResult Approve(long id, long mallId, bool isForce, long shopAddressID = 0)
        {
            try
            {
                var api = string.Format("{0}?id={1}&isForce={2}&shopAddressID={3}&mallId={4}", CMSAPIUrlConfig.ReturnOrder_ApproveMall, id, isForce, shopAddressID, mallId);
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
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
        /// 退款审批通过
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderDeliveredMall)]
        public ActionResult Delivered(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_DeliveredMall, id) + "?mallID=" + MallID;
                //var result = CMSAPIClient._client.Post<Result>(api, null);
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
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
        /// 重置审核
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderDelivered)]
        public ActionResult ApproveReset(long id, long mallId)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_ApproveReset, id) + "?mallId=" + mallId;
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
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
        /// 退款驳回
        /// </summary>
        /// <param name="id"></param>
        /// <param name="reason">驳回原因</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcessMall)]
        public ActionResult Reject(long id, string reason)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_RejectMall, id);
                var dic = new Dictionary<string, string>();
                dic.Add("reason", reason);
                dic.Add("mallID", MallID.ToString());
                var result = CMSAPIClient._client.Post<Result>(api, new Dictionary<string, string>(), dic);
                return Json(result);

            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error, ex.Message));
            }
        }

        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderReturn)]
        public ActionResult Return(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_Return, id);
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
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