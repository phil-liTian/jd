using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using Mc.Mall.Service.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System.Threading.Tasks;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Core;
using Swashbuckle.Swagger.Annotations;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderController : BaseApiController
    {
        /// <summary>
        /// 订单信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderDetail)]
        [CheckUltraVires]
        public Result<OrderRoot> Get(long orderID, long mallID,long shopID=0,CallerSource source = CallerSource.Shopping)
        {
            return OrderBusiness.GetInstance.Get(orderID, mallID, shopID, false,source);
        }


        /// <summary>
        ///获取所有开通积分商城的商城
        /// </summary>
        /// <returns></returns>
        public Result<List<MallInfoModel>> GetOpenedMalls()
        {
            return OrderBusiness.GetInstance.GetOpenedMalls();
        }

        /// <summary>
        /// 订单快递信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        [CheckUltraVires]
        public Result<OrderExpress> GetOrderExpress(long mallID,long orderID, long returnOrderID)
        {
            return OrderBusiness.GetInstance.OrderExpress(mallID,orderID, returnOrderID);
        }

        /// <summary>
        /// 获取订单评论
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckUltraVires]
        public Result<OrderComment> GetOrderComment(long mallID,long orderID)
        {
            return OrderBusiness.GetInstance.OrderComment(mallID,orderID);
        }


        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="seacrh"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.OrderList, PermissionType.Shop_Order_Manage)]
        [CheckUltraVires]
        public Result<OrderDomain> OrderSearch(OrderSearch seacrh)
        {
            if (CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser && seacrh.IsPCL != 1 && !CheckPMSAttribute.Check(seacrh.MallID))
            {
                return new Result<OrderDomain> { Code = CodeEnum.Success, Data = new OrderDomain() };
            }
            return OrderBusiness.GetInstance.Search(seacrh, false); 
        }


        /// <summary>
        /// 订单列表查询
        /// </summary>
        /// <param name="seacrh"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OrderList)]
        public Result<OrderDomain> OrderSearchForPCL(OrderSearch seacrh)
        {
            return OrderBusiness.GetInstance.Search(seacrh, false);
        }


        /// <summary>
        /// 订单对账单导出Excel
        /// 订单列表数量查询
        /// </summary>
        /// <param name="seacrh"></param>
        /// <returns></returns>
        public Result<int> OrderSearchCount(OrderSearch seacrh)
        {
            return OrderBusiness.GetInstance.SearchCount(seacrh);
        }

        /// <summary>
        /// 对账单导出Excel
        /// </summary>
        /// <param name="search">查询条件DTO</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderExport)]
        [CheckUltraVires]
        public async Task<Result> AccountStatementExport(OrderSearch search)
        {
            return await OrderBusiness.GetInstance.AccountStatementExport(search, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        /// <summary>
        /// 订单列表导出Excel
        /// </summary>
        /// <param name="search">查询条件DTO</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderExport)]
        [CheckUltraVires]
        public async Task<Result> OrderExport(OrderSearch search)
        {
            return await OrderBusiness.GetInstance.OrderExport(search, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        /// <summary>
        /// 发货后，更新物流单号
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        [CheckUltraVires]
        public Result OrderUpdateExpress(OrderUpdateExpress orderUpdateExpress)
        {
            return OrderBusiness.GetInstance.UpdateExpress(orderUpdateExpress, this.CurrentCMSUser);
        }

        /// <summary>
        ///  订单物流发货
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        [CheckUltraVires]
        public Result OrderSend(OrderUpdate orderUpdate)
        {
            return OrderBusiness.GetInstance.Send(orderUpdate, this.CurrentCMSUser);
        }

        /// <summary>
        ///  用于开普勒订单MQ接受失败后的异常处理，一键将订单置已发货状态
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public Result JDCPTManulSend(OrderUpdate orderUpdate)
        {
            return OrderBusiness.GetInstance.JDCPTManulSend(orderUpdate, this.CurrentCMSUser);
        }
        /// <summary>
        /// 京东同城速配
        /// </summary>
        /// <param name="orderJDSend"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public Result OrderJDSend(OrderJDSend orderJDSend)
        {
            return OrderBusiness.GetInstance.JDSend(orderJDSend, this.CurrentCMSUser);
        }

        /// <summary>
        /// 京东同城速配取消
        /// </summary>
        /// <param name="orderJDSend"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public Result OrderJDSendCancel(OrderJDSendCancel orderJDSendCancel)
        {
            return OrderBusiness.GetInstance.JDSendCancel(orderJDSendCancel, this.CurrentCMSUser);
        }

        /// <summary>
        ///  订单添加备注
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public Result AddOrUpdateOrderNote(Order order)
        {
            return OrderBusiness.GetInstance.AddOrUpdateOrderNote(order, this.CurrentCMSUser);
        }

        /// <summary>
        /// 确认订单
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [CheckUltraVires]
        public Result OrderAccept(OrderUpdate orderUpdate)
        {
            return OrderBusiness.GetInstance.Accept(orderUpdate, this.CurrentCMSUser);
        }

        /// <summary>
        /// 第三方订单重试
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        public Result OrderRetry3TPPay(OrderUpdate orderUpdate)
        {
            return OrderBusiness.GetInstance.OrderRetry3TPPay(orderUpdate, this.CurrentCMSUser);
        }

        /// <summary>
        /// 发券失败后的重试
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        public Result RetrySendCoupon(OrderUpdate orderUpdate)
        {
            return OrderBusiness.GetInstance.RetrySendCoupon(orderUpdate, this.CurrentCMSUser);
        }

        /// <summary>
        /// 通知用户退款-用户京东订单创建失败，或超时未接单的情况下
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        public Result InformUserToReturn(OrderUpdate orderUpdate)
        {
            return OrderBusiness.GetInstance.InformUserToReturn(orderUpdate, this.CurrentCMSUser);
        }

        /// <summary>
        /// 商家确认收获-用户京东速配拒收情况
        /// </summary>
        /// <param name="orderUpdate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public Result InboundOrder(OrderUpdate orderUpdate)
        {
            return OrderBusiness.GetInstance.InboundOrder(orderUpdate, this.CurrentCMSUser);
        }

        /// <summary>
        /// only develop 订单变更为支付状态 仅适合非自提的
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [Obsolete]
        public Result GetOrderPayed(long orderID)
        {
            return OrderBusiness.GetInstance.OrderPayed(orderID, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取历史记录 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckUltraVires]
        public Result GetHistory(long mallID,long orderID)
        {
            return new OrderHistoryBusiness().History(mallID, orderID);
        }


        /// <summary>
        /// 获取历史记录明细 
        /// </summary>
        /// <param name="historyID"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUltraVires]
        public Result GetHistoryDetail(string historyID,long mallId)
        {
            return new OrderHistoryBusiness().HistoryDetail(historyID, mallId);
        }


        /// <summary>
        ///  快递信息 给CMSV2使用
        /// </summary>
        /// <param name="ecode"></param>
        /// <param name="enumber"></param>
        /// <returns></returns>
        public Result GetOldOrderExpress(string ecode, string enumber)
        {
            return OrderBusiness.GetInstance.OrderExpressOld(ecode, enumber);
        }

        /// <summary>
        /// 获取发券明细
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<Result> GetCouponDetailList(long orderID)
        {
            return await OrderBusiness.GetInstance.GetCouponDetailList(orderID);
        }

        #region 订单优惠明细修改时间

        /// <summary>
        /// 手动修改订单的明细自提有效期时间
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public Result SetOrderDetailPickUpEndTime(long id)
        {
            var res = OrderBusiness.GetInstance.SetOrderDetailPickUpEndTime(id);
            return new Result() { Code = res ? CodeEnum.Success : CodeEnum.Error };
        }

        #endregion


        /// <summary>
        /// 京东速配单 转成普通物流订单
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderSend)]
        public Result JDSendToOrdinary(JDSendToOrdinaryRequest request)
        {
            return OrderBusiness.GetInstance.JDSendToOrdinary(request, CurrentCMSUser);
        }

        /// <summary>
        /// 订单批量受理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAccept)]
        [CheckUltraVires]
        public Result AcceptBatch(OrderAcceptBatchRequest request) {
            return OrderBusiness.GetInstance.OrderAcceptBatch(request, CurrentCMSUser);
        }

        /// <summary>
        /// 订单一键受理（仅受理 物流单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderAcceptAll)]
        [CheckUltraVires]
        public Result AcceptAll(OrderSearch request) {
            return OrderBusiness.GetInstance.OrderAcceptAll(request, CurrentCMSUser);
        }


        /// <summary>
        /// 获取订单预约提货商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<List<OrderPrePickUpDetailModel>> GetOrderPrePickUpDetail(GetOrderPrePickUpDetailRequest request)
        {
            return OrderBusiness.GetInstance.GetOrderPrePickUpDetail(request);
        }

        /// <summary>
        /// 流水单导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.OrderExport)]
        public async Task<Result> OrderDaybookExport(OrderDaybookExportRequest request) {
            return await OrderBusiness.GetInstance.OrderDaybookExport(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        /// <summary>
        /// 线上发货
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public async Task<Result> DeliveryOnline(OnlineDeliveryRequest request)
        {
            return await OrderBusiness.GetInstance.DeliveryOnline(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取发货信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Result<GetOrderOnlieDeliveryModel>> GetOrderOnlieDelivery(GetOrderOnlieDeliveryRequest request) {
            return await OrderBusiness.GetInstance.GetOrderOnlieDelivery(request);
        }

        /// <summary>
        /// 运单取消
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>

        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        public async Task<Result> OnlineDeliveryCancel(long mallId, long shopId, long orderId) {
            return await OrderBusiness.GetInstance.OnlineDeliveryCancel(mallId,shopId,orderId,CurrentCMSUser);
        }
    }
}
