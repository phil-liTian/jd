using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.Flush;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.JD.JDProduct;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单退款
    /// </summary>
    public class ReturnOrderController : BaseApiController
    {
        /// <summary>
        /// 退单列表查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [CheckPermissions(PermissionType.ReturnOrderList, PermissionType.Shop_Order_Manage)]
        [HttpPost]
        public Result Search(ReturnOrderSearch search)
        {
            //if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser && search.IsPCL != 1 && !CheckPMSAttribute.Check(search.MallID))
            //{
            //    return new Result<ReturnOrderDomain> { Code = CodeEnum.Success, Data = new ReturnOrderDomain() };
            //}
            return ReturnOrderBusiness.GetInstance.Search(search, false, this.CurrentCMSUser);
        }

        /// <summary>
        /// 退单列表查询(公共库层)
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ReturnOrderList)]
        [HttpPost]
        public Result SearchForPCL(ReturnOrderSearch search)
        {
            return ReturnOrderBusiness.GetInstance.Search(search, false, this.CurrentCMSUser);
        }

        /// <summary>
        /// 退单列表数量查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.ReturnOrderList, PermissionType.Shop_Order_Manage, PermissionType.PCL_ReturnOrderList)]
        [CheckUltraVires]
        public Result SearchCount(ReturnOrderSearch search)
        {
            return ReturnOrderBusiness.GetInstance.SearchCount(search, CurrentCMSUser);
        }

        /// <summary>
        /// 退单列表导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderExport)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result> OrderExport(ReturnOrderSearch search)
        {
            return await ReturnOrderBusiness.GetInstance.OrderExportTask(search, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }

        /// <summary>
        /// 退款申请通过 -状态流转 - 商户层、PCL层操作
        /// </summary>
        /// <param name="id">退单ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <param name="shopAddressID">退货地址ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcess)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public async Task<Result> Approve([FromRouteAndQuery] long id, long mallId, bool isForce, long shopAddressID = 0)
        {
            return await ReturnOrderBusiness.GetInstance.Approve(id, mallId, isForce, this.CurrentCMSUser, shopAddressID);
        }

        /// <summary>
        /// 退款申请通过 -状态流转-商场层操作
        /// </summary>
        /// <param name="id">退单ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <param name="shopAddressID">退货地址ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcessMall)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public async Task<Result> Approve_Mall([FromRouteAndQuery] long id, long mallId, bool isForce, long shopAddressID = 0)
        {
            return await ReturnOrderBusiness.GetInstance.Approve(id, mallId, isForce, this.CurrentCMSUser, shopAddressID);
        }

        /// <summary>
        /// 重置审核通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcess)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result ApproveReset([FromRouteAndQuery] long id, long mallId)
        {
            return ReturnOrderBusiness.GetInstance.ApproveReset(id, mallId, this.CurrentCMSUser);
        }


        /// <summary>
        /// 重新获取商家退货地址
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="returnOrderID">退单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcess)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result RegainShopAddress(long orderID, long returnOrderID, long mallID)
        {
            return ReturnOrderBusiness.GetInstance.RegainShopAddress(orderID, returnOrderID, mallID, this.CurrentCMSUser);
        }

        /// <summary>
        /// 退款-确认收货 开始打款 -商户层、PCL层操作
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderDelivered)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public async Task<Result> Delivered([FromRouteAndQuery] long id, long mallId)
        {
            return await ReturnOrderBusiness.GetInstance.Delivered(id, mallId, this.CurrentCMSUser);
        }
        /// <summary>
        /// 退款-确认收货 开始打款 -商场层操作
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderDeliveredMall)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public async Task<Result> Delivered_Mall([FromRouteAndQuery] long id, long mallId)
        {
            return await ReturnOrderBusiness.GetInstance.Delivered(id, mallId, this.CurrentCMSUser);
        }
        /// <summary>
        /// 退款申请驳回
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcess)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public async Task<Result> Reject([FromRouteAndQuery] long id, long mallId, string reason)
        {
            return await ReturnOrderBusiness.GetInstance.Reject(id, mallId, reason, this.CurrentCMSUser);
        }

        /// <summary>
        /// 退款申请驳回 -商场层
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ReturnOrderProcessMall)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public async Task<Result> Reject_Mall([FromRouteAndQuery] long id, long mallId, string reason)
        {
            return await ReturnOrderBusiness.GetInstance.Reject(id, mallId, reason, this.CurrentCMSUser);
        }

        /// <summary>
        /// 分账退还 回调(支付中心回调)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.DevelopOperate)]
        public Result RebateReturn(string TRReturnNo)
        {
            return ReturnOrderBusiness.GetInstance.RebateRefundNotify(TRReturnNo);
        }


        /// <summary>
        /// 确认退款重试
        /// </summary>
        /// <returns></returns>
        [CheckPermissions(PermissionType.ReturnOrderDelivered, PermissionType.ReturnOrderDeliveredMall)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result ReDelivered([FromRouteAndQuery] long id, long mallId)
        {
            return ReturnOrderBusiness.GetInstance.ReDelivered(id, mallId, this.CurrentCMSUser);
        }


        /// <summary>
        /// 退款标记
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermissions(PermissionType.ReturnOrderDelivered, PermissionType.ReturnOrderDeliveredMall)]
        public Result RefundRemark(ReturnRemarkRequest request)
        {
            return ReturnOrderBusiness.GetInstance.RefundRemark(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取退款单标记处理内容
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.ReturnOrderDelivered, PermissionType.ReturnOrderDeliveredMall)]
        [CheckUltraVires]
        public Result<GetRefundRemarkDomain> GetRefundRemark(long returnOrderId, long mallId)
        {
            return ReturnOrderBusiness.GetInstance.GetRefundRemark(returnOrderId, mallId);
        }


        /// <summary>
        /// 退款订单手动处理(退款完成) 
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        //[HttpGet]
        //public Result DealReturnOrderByHand(long returnOrderId) {
        //    var result = new Result();
        //    if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser) {
        //        result.SetError("没有权限");
        //        return result;
        //    }
        //    return ReturnOrderBusiness.GetInstance.DealReturnOrderByHand(returnOrderId);
        //}


        /// <summary>
        /// 京东开普勒订单 第三方接口创建订单失败 手动给用户退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public Result JDOrderRefundByHand(JDOrderRefundByHandRequest request)
        {
            return ReturnOrderBusiness.GetInstance.JDOrderRefundByHand(request);
        }


        #region 手动退款

        /// <summary>
        /// 手动退款 仅内部人员使用
        /// </summary>
        /// <param name="reuqest"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public async Task<Result> RefundByHand(RefundByHandReuqest reuqest)
        {
            return await ReturnOrderBusiness.GetInstance.RefundByHand(reuqest);
        }

        /// <summary>
        /// 根据订单号获取订单商品信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public Result GetOrderProduct(string orderNo)
        {
            if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return new Result
                {
                    Code = CodeEnum.PermissionDenied,
                    Message = "无权限使用"
                };
            }
            return ReturnOrderBusiness.GetInstance.GetOrderProduct(orderNo);
        }


        /// <summary>
        /// 手动退运费款 仅内部人员使用
        /// </summary>
        /// <param name="reuqest"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public Result RefundPostFee(RefundByHandReuqest reuqest)
        {
            if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return new Result
                {
                    Code = CodeEnum.PermissionDenied,
                    Message = "无权限使用"
                };
            }
            return ReturnOrderBusiness.GetInstance.RefundPostFee(reuqest);
        }

        #endregion

        /// <summary>
        /// 批量确认退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.ReturnOrderDelivered)]
        public async Task<Result> DeliveredBatch(BatchDeliveredRequest request)
        {
            return await ReturnOrderBusiness.GetInstance.DeliveredBatch(request, this.CurrentCMSUser);
        }



        /// <summary>
        /// 退款申请通过 -状态流转 - 商户层、PCL层操作
        /// </summary>
        /// <param name="id">退单ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <param name="shopAddressID">退货地址ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [HttpGet]
        [CheckUltraViresPCL]
        public async Task<Result> ApproveForPCL([FromRouteAndQuery] long id, long mallId, bool isForce, long shopAddressID = 0)
        {
            return await ReturnOrderBusiness.GetInstance.Approve(id, mallId, isForce, this.CurrentCMSUser, shopAddressID);
        }


        /// <summary>
        /// 重新获取商家退货地址
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="returnOrderID">退单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        [HttpPost]
        [HttpGet]
        public Result RegainShopAddressForPCL(long orderID, long returnOrderID, long mallID)
        {
            return ReturnOrderBusiness.GetInstance.RegainShopAddress(orderID, returnOrderID, mallID, this.CurrentCMSUser);
        }


        /// <summary>
        /// 退款-确认收货 开始打款 -商户层、PCL层操作
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        [HttpPost]
        [HttpGet]
        public async Task<Result> DeliveredForPCL([FromRouteAndQuery] long id, long mallId)
        {
            return await ReturnOrderBusiness.GetInstance.Delivered(id, mallId, this.CurrentCMSUser);
        }

        /// <summary>
        /// 重置审核通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        public Result ApproveResetForPCL([FromRouteAndQuery] long id, long mallId)
        {
            return ReturnOrderBusiness.GetInstance.ApproveReset(id, mallId, this.CurrentCMSUser);
        }

        /// <summary>
        /// 退款申请驳回
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresPCL]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public async Task<Result> RejectForPCL([FromRouteAndQuery] long id, long mallId, string reason)
        {
            return await ReturnOrderBusiness.GetInstance.Reject(id, mallId, reason, this.CurrentCMSUser);
        }


        /// <summary>
        /// 确认退款重试
        /// </summary>
        /// <returns></returns>
        [CheckPermissions(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        [HttpPost]
        [HttpGet]
        public Result ReDeliveredForPCL([FromRouteAndQuery] long id, long mallId)
        {
            return ReturnOrderBusiness.GetInstance.ReDelivered(id, mallId, this.CurrentCMSUser);
        }

        /// <summary>
        /// 退款标记
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresPCL]
        [CheckPermissions(PermissionType.PCL_OperateTool)]
        public Result RefundRemarkForPCL(ReturnRemarkRequest request)
        {
            return ReturnOrderBusiness.GetInstance.RefundRemark(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取退款单标记处理内容
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        public Result<GetRefundRemarkDomain> GetRefundRemarkForPCL(long returnOrderId)
        {
            return ReturnOrderBusiness.GetInstance.GetRefundRemark(returnOrderId, 0);
        }


        /// <summary>
        /// 退单列表导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ReturnOrderList)]
        [CheckUltraViresPCL]
        [HttpPost]
        public async Task<Result> PCLOrderExport(ReturnOrderSearch search)
        {
            return await ReturnOrderBusiness.GetInstance.OrderExportTask(search, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }


        /// <summary>
        /// 刷数据   
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="index"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DevelopOperate)]
        public string ReturnConsume(long mallId, int index, int size = 50)
        {
            return ReturnOrderFlushBusiness.GetInstance.ReturnConsume(mallId, index, size);
        }


        #region 集团层

        /// <summary>
        /// 退单列表查询(公共库层)
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public Result SearchForGroup(ReturnOrderSearch search)
        {
            return ReturnOrderBusiness.GetInstance.Search(search, false, this.CurrentCMSUser);
        }


        /// <summary>
        /// 退款申请通过 -状态流转 - 集团层操作
        /// </summary>
        /// <param name="id">退单ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <param name="shopAddressID">退货地址ID</param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<Result> ApproveForGroup([FromRouteAndQuery] long id, long mallId, bool isForce, long groupId, long shopAddressID = 0)
        {
            return await ReturnOrderBusiness.GetInstance.Approve(id, mallId, isForce, this.CurrentCMSUser, shopAddressID, groupId);
        }

        /// <summary>
        /// 退款申请驳回
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<Result> RejectForGroup([FromRouteAndQuery] long id, long mallId, string reason, long groupId)
        {
            return await ReturnOrderBusiness.GetInstance.Reject(id, mallId, reason, this.CurrentCMSUser, groupId);
        }



        /// <summary>
        /// 退款-确认收货 开始打款 -商户层、PCL层操作
        /// </summary>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<Result> DeliveredForGroup([FromRouteAndQuery] long id, long mallId, long groupId)
        {
            return await ReturnOrderBusiness.GetInstance.Delivered(id, mallId, this.CurrentCMSUser, groupId: groupId);
        }


        /// <summary>
        /// 批量确认退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<Result> DeliveredBatchForGroup(BatchDeliveredRequest request)
        {
            return await ReturnOrderBusiness.GetInstance.DeliveredBatch(request, this.CurrentCMSUser);
        }


        /// <summary>
        /// 确认退款重试
        /// </summary>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.GroupOrder)]
        public Result ReDeliveredForGroup([FromRouteAndQuery] long id, long groupId)
        {
            return ReturnOrderBusiness.GetInstance.ReDelivered(id, 0, this.CurrentCMSUser, groupId: groupId);
        }



        /// <summary>
        /// 退款标记
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupOrder)]
        public Result RefundRemarkForGroup(ReturnRemarkRequest request)
        {
            return ReturnOrderBusiness.GetInstance.RefundRemark(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 退单列表导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupOrder)]
        public async Task<Result> GroupOrderExport(ReturnOrderSearch search)
        {
            return await ReturnOrderBusiness.GetInstance.OrderExportTask(search, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }

        /// <summary>
        /// 获取退款单标记处理内容
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.GroupOrder)]
        [CheckUltraViresGroup]
        public Result<GetRefundRemarkDomain> GetRefundRemarkForGroup(long returnOrderId,long groupId)
        {
            return ReturnOrderBusiness.GetInstance.GetRefundRemark(returnOrderId, 0);
        }
        #endregion


        /// <summary>
        /// 抖音后台强制退款功能
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        public async Task<Result> RefundForceForTiktok(RefundForceForTiktokRequest request)
        {
            return await ReturnOrderBusiness.GetInstance.RefundForceForTiktok(request, this.CurrentCMSUser);
        }
    }
}