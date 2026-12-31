using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ContractModel;
using ShoppingMall.Code;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.Service.Repository;
using System.Transactions;
using System.Data.SqlClient;
using MongoDB.Driver;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;

namespace ShoppingMallService.Business
{
   public  class RMISBusiness
    {
        #region GetInstance

        private static Lazy<RMISBusiness> _instance = new Lazy<RMISBusiness>(() => new RMISBusiness());
        public static RMISBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Init Repo
        RMISSyncTaskRepository RMISSyncTaskRep => RepositoryContainer.Resolve<RMISSyncTaskRepository>();

        /// <summary>
        /// 优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep=> RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        MallConfigRepository mallConfigRep=> RepositoryContainer.Resolve<MallConfigRepository>();

        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        /// <summary>
        /// 订单拓展表
        /// </summary>
        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();
        #endregion

        /// <summary>
        /// 昂捷商品扫描 - Hangfire轮询任务
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public ResponseModel ScanRMISProduct()
        {
            ResponseModel result = new ResponseModel();

            RMISSyncTaskRep.UpdateMany(x =>true, t => t.Set(x => x.Status, Mc.Mall.Enum.Status.Normal)
                              .Set(x => x.ExcuteCount, 0).Set(x => x.Message, ""));

            return result;
        }


        /// <summary>
        /// 昂捷退货
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="orderDetails"></param>
        public void RMISReturn(Order order, ReturnOrder orderReturn, List<OrderDetail> orderDetails, List<OrderDetailExpand> orderDetailExpands)
        {
            //先调用【2.7.4增加销售退单接口】
            List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID);
            var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID);
            MallConfig mallConfig = mallConfigRep.Get(x => x.MallID == order.MallID);
            var addRMISReturnOrderRes = RMIS_OrderService.GetInstance.RMIS_AddReturnSalesOrder<object>(orderReturn, order, mallConfig,orderExpand, orderDetails, mallConfigRep.GetByMallID, orderPromotionDetails, orderDetailExpands);
            if (!addRMISReturnOrderRes.IsSuccess)
            {
                throw new Exception("昂捷增加销售退单失败：" + addRMISReturnOrderRes.Message);
            }

            //再调用【2.8.1商品销售单退货入库】
            var salesOrderEntryRes = RMIS_OrderService.GetInstance.RMIS_SalesOrderEntry<object>(orderReturn.MallID, orderReturn.RefundNo);
            if (!salesOrderEntryRes.IsSuccess)
            {
                throw new Exception("昂捷退货入库失败：" + salesOrderEntryRes.Message);
            }
        }

        /// <summary>
        /// 昂捷退款
        /// </summary>
        /// <param name="context"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailOrl"></param>
        /// <param name="isLastReturnOrder"></param>
        public void RMISRefund(EFContext context, Order order, OrderDetail orderDetailOrl, bool isLastReturnOrder)
        {
            if (isLastReturnOrder)
            {
                //未发货全部退款，调用【2.7.3取消销售订单】
                var returnSalesOrderRes = RMIS_OrderService.GetInstance.ReturnSalesOrder<object>(order);
                if (!returnSalesOrderRes.IsSuccess)
                {
                    throw new Exception("昂捷取消销售订单失败：" + returnSalesOrderRes.Message);
                }
            }
            else
            {
                var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID);
                MallConfig mallConfig = mallConfigRep.Get(x => x.MallID == order.MallID);
                var orderDetailExpandList = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
                //未发货部分退款，调用【2.7.2修改销售订单】
                var orderAllDetails = context.OrderDetails.Where(r => r.OrderID == order.ID && r.OrderMode == OrderMode.Order &&
                                                     r.Status == Mc.Mall.Enum.Status.Normal).ToList();
                List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID && x.Type == OrderPromotionDetailType.Order);
                var returnOrderDetailIds = context.ReturnOrders.Where(x => x.OrderID == order.ID && (x.ReturnOrderStatus == ReturnOrderStatus.Approved || x.ReturnOrderStatus == ReturnOrderStatus.ReturnFail || x.ReturnOrderStatus == ReturnOrderStatus.Delivering)).Select(x => x.ReturnOrderDetailID).ToList();
                var returnOrderDetails = context.OrderDetails.Where(x => x.OrderID == order.ID && x.OrderMode == OrderMode.ReplenishOrder && returnOrderDetailIds.Contains(x.ID)).ToList();
                List<OrderPromotionDetail> returnOrderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID && x.Type == OrderPromotionDetailType.OrderBack && returnOrderDetailIds.Contains(x.OrderDetailId));
                var updateSalesOrderRes = RMIS_OrderService.GetInstance.UpdateSalesOrder<object>(order, mallConfig, orderExpand, orderAllDetails, orderDetailOrl, mallConfigRep.GetByMallID, orderPromotionDetails, orderDetailExpandList, returnOrderDetails, returnOrderPromotionDetails);
                if (!updateSalesOrderRes.IsSuccess)
                {
                    throw new Exception("昂捷修改销售订单失败：" + updateSalesOrderRes.Message);
                }
            }
        }


    }
}
