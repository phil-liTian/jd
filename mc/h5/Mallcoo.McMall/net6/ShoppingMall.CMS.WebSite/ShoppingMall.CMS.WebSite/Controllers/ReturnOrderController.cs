using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.Service.ContractModel;
using System.Threading.Tasks;
using ShoppingMall.CMS.BusinessModel.JD.JDProduct;
using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel.Request;
using Mall.Entity;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商铺退单列表
    /// </summary>
    public class ReturnOrderController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.ReturnOrderList)]
        public ActionResult Index()
        {
            var model = new OrderIndexModel();

            if (ViewBag.IsPcl == 1)
            {
                var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);
                model.Malls = resultMalls.Data ?? new List<MallInfoModel>();
            }

            return View(model);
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
                    throw result.Exception ?? new Exception(result.Message);
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        [HttpPost]
        [CheckPermission(PermissionType.OrderExport)]
        public async Task<JsonResult> Export(ReturnOrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<ReturnOrderSearch, Result>(CMSAPIUrlConfig.ReturnOrder_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 退款审批通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isForce">是否强制退款</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcess)]
        public ActionResult Approve(long id, long mallId, bool isForce, long shopAddressID = 0)
        {
            try
            {
                var api = string.Format("{0}?id={1}&isForce={2}&shopAddressID={3}&mallId={4}", CMSAPIUrlConfig.ReturnOrder_Approve, id, isForce, shopAddressID, mallId);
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
        /// 重新获取商家收货地址
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isForce">是否强制退款</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcess)]
        public ActionResult RegainShopAddress(long orderID, long returnOrderID, long mallId)
        {
            var api = string.Format("{0}?orderID={1}&returnOrderID={2}&mallId={3}", CMSAPIUrlConfig.ReturnOrder_RegainShopAddress, orderID, returnOrderID, mallId);
            var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
            return Json(new { Code = result.Code, Message = result.Message });
        }

        /// <summary>
        /// 退款审批通过
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderDelivered)]
        public ActionResult Delivered(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_Delivered, id) + "?mallId=" + MallID;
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
        [CheckPermission(PermissionType.ReturnOrderProcess)]
        public ActionResult Reject(long id, string reason)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_Reject, id);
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
        /// 退款重试
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionType.ReturnOrderDelivered)]
        [HttpPost]
        public ActionResult ReDelivered(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_ReDelivered, id) + "?mallID=" + MallID;
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    return Json(new { AlertMessage = result.Exception.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 退款单标记退款完成
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionType.ReturnOrderDelivered)]
        [HttpPost]
        public ActionResult RefundRemark(ReturnRemarkRequest request)
        {
            var result = new Result();
            try
            {
                request.MallID = MallID;
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_RefundRemark, MallID);
                result = CMSAPIClient._client.Post<ReturnRemarkRequest, Result>(api, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }

        /// <summary>
        /// 获取退款单标记内容
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        public ActionResult GetRefundRemark(long returnOrderId)
        {
            var result = new Result<GetRefundRemarkDomain>();
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_GetRefundRemark, MallID, returnOrderId);
                result = CMSAPIClient._client.Get<Result<GetRefundRemarkDomain>>(api);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }

        /// <summary>
        /// 京东开普勒订单 第三方接口创建订单失败 手动给用户退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ActionResult JDOrderRefundByHand(JDOrderRefundByHandRequest request)
        {
            var result = new Result();
            try
            {
                result = CMSAPIClient._client.Post<JDOrderRefundByHandRequest, Result>(CMSAPIUrlConfig.ReturnOrder_JDOrderRefundByHand, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }


        #region 手动退款

        /// <summary>
        /// 后台手动给用户退款
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.DevelopOperate)]
        public ActionResult Refund()
        {

            return View();
        }

        /// <summary>
        /// 后台手动给用户退款 仅内部人员使用
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public ActionResult RefundByHand(RefundByHandReuqest reuqest)
        {
            var result = new Result();
            try
            {
                result = CMSAPIClient._client.Post<RefundByHandReuqest, Result>(CMSAPIUrlConfig.ReturnOrder_RefundByHand, reuqest);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }

        /// <summary>
        /// 根据订单号获取订单商品信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetOrderProduct(string orderNo)
        {
            var result = new Result<List<GetOrderProductDto>>();
            try
            {
                result = CMSAPIClient._client.Post<object, Result<List<GetOrderProductDto>>>(CMSAPIUrlConfig.ReturnOrder_GetOrderProduct + "?orderNo=" + orderNo, null);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }

        /// <summary>
        /// 后台手动给用户退运费 仅内部人员使用
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RefundPostFee(RefundByHandReuqest reuqest)
        {
            var result = new Result();
            try
            {
                result = CMSAPIClient._client.Post<RefundByHandReuqest, Result>(CMSAPIUrlConfig.ReturnOrder_RefundPostFee, reuqest);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }
        #endregion

        /// <summary>
        /// 批量确认退款
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderDelivered)]
        public ActionResult BatchDelivered(BatchDeliveredRequest request)
        {
            var result = new Result();
            try
            {
                result = CMSAPIClient._client.Post<BatchDeliveredRequest, Result>(CMSAPIUrlConfig.ReturnOrder_BatchDelivered, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
                return Json(result);
            }
        }

        #region 公共商品库
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ReturnOrderList)]
        public ActionResult PCLIndex()
        {
            var model = new OrderIndexModel();

            if (ViewBag.IsPcl == 1)
            {
                var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);
                model.Malls = resultMalls.Data ?? new List<MallInfoModel>();
            }

            return View("Index", model);
        }


        /// <summary>
        /// 退单数据(公共库层)
        /// </summary>
        /// <returns></returns>
        [CheckMaintBatch(ProdCode, TiktokProdCode)]
        [CheckPermission(PermissionType.PCL_ReturnOrderList)]
        public ActionResult ReturnOrdersForPCL(ReturnOrderSearch search)
        {
            try
            {
                var viewModel = new ReturnOrdersModel();
                var result = CMSAPIClient._client.Post<ReturnOrderSearch, Result<ReturnOrderDomain>>(CMSAPIUrlConfig.ReturnOrder_SearchForPCL, search);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.ReturnOrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.ReturnOrderCount, "Order.getOrderList({0})");
                    return View("ReturnOrders", viewModel);
                }
                else
                {
                    throw result.Exception ?? new Exception(result.Message);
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
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult ApprovePCL(long id, long mallId, bool isForce, long shopAddressID = 0)
        {
            try
            {
                var api = string.Format("{0}?id={1}&isForce={2}&shopAddressID={3}&mallId={4}", CMSAPIUrlConfig.PCL_ReturnOrder_Approve, id, isForce, shopAddressID, mallId);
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
        /// 重新获取商家收货地址
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isForce">是否强制退款</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult RegainShopAddressPCL(long orderID, long returnOrderID, long mallId)
        {
            var api = string.Format("{0}?orderID={1}&returnOrderID={2}&mallId={3}", CMSAPIUrlConfig.PCL_ReturnOrder_RegainShopAddress, orderID, returnOrderID, mallId);
            var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
            return Json(new { Code = result.Code, Message = result.Message });
        }

        /// <summary>
        /// 退款审批通过
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult DeliveredPCL(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.PCL_ReturnOrder_Delivered, id) + "?mallId=" + MallID;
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
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult ApproveResetPCL(long id, long mallId)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.PCL_ReturnOrder_ApproveReset, id) + "?mallId=" + mallId;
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
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult RejectPCL(long id, string reason)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.PCL_ReturnOrder_Reject, id);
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
        /// 退款重试
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        public ActionResult ReDeliveredPCL(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.PCL_ReturnOrder_ReDelivered, id) + "?mallID=" + MallID;
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    return Json(new { AlertMessage = result.Exception.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 退款单标记退款完成
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        public ActionResult RefundRemarkPCL(ReturnRemarkRequest request)
        {
            var result = new Result();
            try
            {
                request.MallID = MallID;
                var api = string.Format(CMSAPIUrlConfig.PCL_ReturnOrder_RefundRemark, MallID);
                result = CMSAPIClient._client.Post<ReturnRemarkRequest, Result>(api, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }

        /// <summary>
        /// 获取退款单标记内容
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult GetRefundRemarkPCL(long returnOrderId)
        {
            var result = new Result<GetRefundRemarkDomain>();
            try
            {
                var api = string.Format(CMSAPIUrlConfig.PCL_ReturnOrder_GetRefundRemark, MallID, returnOrderId);
                result = CMSAPIClient._client.Get<Result<GetRefundRemarkDomain>>(api);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }


        /// <summary>
        /// 第三方退款单重试
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [HttpPost]
        public ActionResult Retry3TPRefund(long returnOrderId)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.ReturnOrder_Retry3TPRefund, returnOrderId);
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
        #endregion


        [HttpPost]
        [CheckPermission(PermissionType.PCL_ReturnOrderList)]
        public async Task<JsonResult> PCLExport(ReturnOrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<ReturnOrderSearch, Result>(CMSAPIUrlConfig.PCL_ReturnOrder_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #region 集团层

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult GroupIndex()
        {
            var model = new OrderIndexModel();

            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Group_Order_GetOpenedMalls + GroupID);
            model.Malls = resultMalls.Data ?? new List<MallInfoModel>();
            return View("Index", model);
        }


        /// <summary>
        /// 退单数据(公共库层)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult ReturnOrdersForGroup(ReturnOrderSearch search)
        {
            try
            {
                search.GroupID = GroupID;
                var viewModel = new ReturnOrdersModel();
                var result = CMSAPIClient._client.Post<ReturnOrderSearch, Result<ReturnOrderDomain>>(CMSAPIUrlConfig.Group_ReturnOrder_Search, search);
                if (result.Code == CodeEnum.Success)
                {
                    viewModel.ReturnOrderDomain = result.Data;
                    viewModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.ReturnOrderCount, "Order.getOrderList({0})");
                    return View("ReturnOrders", viewModel);
                }
                else
                {
                    throw result.Exception ?? new Exception(result.Message);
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
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult ApproveForGroup(long id, long mallId, bool isForce, long mgroupId = 0, long shopAddressID = 0)
        {
            try
            {
                var api = string.Format("{0}?id={1}&isForce={2}&shopAddressID={3}&mallId={4}&groupId={5}", CMSAPIUrlConfig.Group_ReturnOrder_Approve, id, isForce, shopAddressID, mallId, mgroupId);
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
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult RejectGroup(long id, string reason, long mgroupId)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.Group_ReturnOrder_Reject, id);
                var dic = new Dictionary<string, string>();
                dic.Add("reason", reason);
                dic.Add("mallID", MallID.ToString());
                dic.Add("groupID", GroupID.ToString());
                var result = CMSAPIClient._client.Post<Result>(api, new Dictionary<string, string>(), dic);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error, ex.Message));
            }
        }


        /// <summary>
        /// 退款审批通过
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult DeliveredGroup(long id, long mgroupId)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.Group_ReturnOrder_Delivered, id) + "?mallId=" + MallID + "&groupId=" + GroupID;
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
        /// 批量确认退款
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult BatchDeliveredForGroup(BatchDeliveredRequest request)
        {
            var result = new Result();
            try
            {
                result = CMSAPIClient._client.Post<BatchDeliveredRequest, Result>(CMSAPIUrlConfig.Group_ReturnOrder_BatchDelivered, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
                return Json(result);
            }
        }

        /// <summary>
        /// 退款重试
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult ReDeliveredGroup(long id)
        {
            try
            {
                var api = string.Format(CMSAPIUrlConfig.Group_ReturnOrder_ReDelivered, id) + "?groupID=" + GroupID;
                var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    return Json(new { AlertMessage = result.Exception.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 退款单标记退款完成
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupOrder)]
        public ActionResult RefundRemarkGroup(ReturnRemarkRequest request)
        {
            var result = new Result();
            try
            {
                request.MallID = MallID;
                result = CMSAPIClient._client.Post<ReturnRemarkRequest, Result>(CMSAPIUrlConfig.Group_ReturnOrder_RefundRemark, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }


        /// <summary>
        /// 集团层 退单导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<JsonResult> GroupExport(ReturnOrderSearch search)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<ReturnOrderSearch, Result>(CMSAPIUrlConfig.Group_ReturnOrder_Export, search);

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 获取退款单标记内容
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        [CheckPermission( PermissionType.GroupOrder)]
        public ActionResult GetRefundRemarkGroup(long returnOrderId)
        {
            var result = new Result<GetRefundRemarkDomain>();
            try
            {
                var api = string.Format(CMSAPIUrlConfig.Group_ReturnOrder_GetRefundRemark, MallID, returnOrderId,GroupID);
                result = CMSAPIClient._client.Get<Result<GetRefundRemarkDomain>>(api);
                return Json(result);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
                return Json(result);
            }
        }
        #endregion


        /// <summary>
        /// 抖音手动退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        public async Task<JsonResult> RefundForceForTiktok(RefundForceForTiktokRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<RefundForceForTiktokRequest, Result>(CMSAPIUrlConfig.TiktokOrder_RefundForceForTiktok, request);

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error, ex.Message));
            }
        }
    }
}