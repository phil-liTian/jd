using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Code;
using ShoppingMall.Entity;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.JDWorldwide;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDWorldwide
{
    /// <summary>
    /// 京东全球购service
    /// </summary>
    public class JDWorldwideOrderService
    {
        #region GetInstance
        private static Lazy<JDWorldwideOrderService> lazy = new Lazy<JDWorldwideOrderService>(() => { return new JDWorldwideOrderService(); });
        private JDWorldwideOrderService() { }
        public static JDWorldwideOrderService GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 将猫酷清关信息推送至JD任务 仓储
        /// </summary>
        private JDWorldwideDeclareTaskRepository jdWorldwideDeclareTaskRep => RepositoryContainer.Resolve<JDWorldwideDeclareTaskRepository>();


        private OrderSkuMappingRepository OrderSkuMappingRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OrderSkuMappingRepository>();
            }
        }
        #endregion

        /// <summary>
        /// 申请清关任务-每批次获取任务数量
        /// </summary>
        private const int APPLY_CLEARANCE_LIMIT = 10;


        private const int APPLY_CLEARANCE_MAX_COUNT = 3;

        #region 申请清关任务
        /// <summary>
        /// 申请清关任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> ApplyClearance()
        {
            #region 获取一批待处理任务
            List<JDWorldwideDeclareTask> taskList = jdWorldwideDeclareTaskRep.GetWaitList(APPLY_CLEARANCE_LIMIT, APPLY_CLEARANCE_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            #endregion

            #region 获取任务相关数据
            List<long> orderIDList = taskList.Select(x => x.OrderID).ToList();
            List<OrderTrade> orderTradeList;
            List<Order> orderList;
            List<OrderDetail> orderDetailList;
            List<OrderSkuMapping> orderSkuMappingList = OrderSkuMappingRep.GetListByOrderIDs(orderIDList, Enum.ProductSource3TP.JDWorldwide);
            using (UnitOfWork work = new UnitOfWork())
            {
                orderList = work.OrderRep.GetListByIds(orderIDList);
                orderTradeList = work.OrderTradeRep.GetListByIDs(orderList.Select(x => x.OrderTradeID));
                orderDetailList = work.OrderDetailRep.GetOrderByOrderIds(orderIDList);
            }
            if (orderList.Count == 0 || orderTradeList.Count == 0 || orderDetailList.Count == 0 || orderSkuMappingList.Count == 0)
            {
                return JobResponse.Bad(null, "未获取到任何订单相关数据");
            }
            #endregion

            //执行成功的任务数量
            int successCount = 0;
            foreach (JDWorldwideDeclareTask task in taskList)
            {
                Order order = orderList.FirstOrDefault(x => x.ID == task.OrderID);
                OrderTrade orderTrade = orderTradeList.FirstOrDefault(x => x.ID == (order?.OrderTradeID ?? 0));
                OrderDetail orderDetail = orderDetailList.FirstOrDefault(x => x.OrderID == order.ID);
                OrderSkuMapping orderSkuMapping = orderSkuMappingList.FirstOrDefault(x => x.OrderID == task.OrderID);
                if (order == null || orderTrade == null || orderDetail == null || orderSkuMapping == null)
                {
                    jdWorldwideDeclareTaskRep.Finish(task.ID, false, "对应订单相关数据为null");
                }

                //调用清关接口
                JobResponse<string> callResposne = await CallJDApplyClearance(orderTrade, order, orderDetail, orderSkuMapping);
                if (callResposne.Code != CodeEnum.Success.GetValue())
                {
                    jdWorldwideDeclareTaskRep.Finish(task.ID, false, callResposne.Message);
                }

                //将订单状态变更为支付清关中
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.OrderClearance(order.ID, 0, "申请清关任务");
                }

                successCount++;
            }

            return JobResponse.Ok(null, $"执行结束，本次共执行 {taskList.Count} 条任务，成功 {successCount} 条");
        }


        public async Task<JobResponse<string>> CallJDApplyClearance(OrderTrade trade, Order order, OrderDetail orderDetail, OrderSkuMapping skuMapping)
        {
            ApiClearanceParam apiParam = GetApplyRequest(trade, order, orderDetail, skuMapping);
            var applyResponse = await ApplyClearanceService.GetInstance.Invoke(ApplyClearanceService.GetInstance.GetRequest(apiParam, Enum.ThirdApiType.JDWorldwide), order.MallID, skuMapping.ThirdPartyOrderNo, Enum.ThirdApiType.JDWorldwide);
            if (applyResponse.code != "0" || applyResponse.result.success == false)
            {
                return JobResponse.Bad(null, $"调用京东申请清关接口失败，失败信息：{applyResponse.result.errMsg}");
            }

            return JobResponse.Ok(null);
        }

        private ApiClearanceParam GetApplyRequest(OrderTrade trade, Order order, OrderDetail orderDetail, OrderSkuMapping skuMapping)
        {
            ApiClearanceParam apiParam = new ApiClearanceParam()
            {
                ebpName = ConfigurationManager.AppSettings["EbpName"],
                ebpCode = ConfigurationManager.AppSettings["EbpCode"],
                isSupervise = 2,
                orderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo),
                outTradeId = order.OrderNo,
                buyerIdType = "1",//固定传1，身份证
                buyerIdNumber = order.IdentityNo,
                buyerName = order.IdentityName,
                buyerPhone = "TODO",
                buyerRegNo = "TODO",
                inspectionEcpCode = ConfigurationManager.AppSettings["InspectionEcpCode"],
                inspectionEcpName = ConfigurationManager.AppSettings["InspectionEcpName"],
                freight = Convert.ToDouble(order.PostFee),
                taxTotal = Convert.ToDouble(order.TotalTax),
                discount = 0,
                consName = order.Receiver,
                consPhone = order.ReceiverPhone,
                consAddress = order.ReceiveAddress,
                orderSum = Convert.ToDouble(order.TotalPrice3),
                shouldPay = Convert.ToDouble(order.TotalPrice3),
                insuredFee = 0,
                currency = "CNY",
                payName = "TODO",
                payCode = "TODO",
                payMethod = "TODO",
                paymentNo = trade.PaymentTradeNo,
                delivery = "42", //中国发货默认传142，客户写死142
                orderCreateTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
            };
            apiParam.apiClearanceSkuInfoList = new List<ApiClearanceSkuParam>();
            apiParam.apiClearanceSkuInfoList.Add(new ApiClearanceSkuParam()
            {
                totalTax = Convert.ToDouble(order.TotalTax),
                totalPrice = Convert.ToDouble(trade.TotalAmount),
                price = Convert.ToDouble(orderDetail.Price),
                num = orderDetail.Quantity,
                skuId = Convert.ToInt64(orderDetail.ProductSpecCode),
                skuCurrency = "CNY"
            });

            return apiParam;
        }
        #endregion
    }
}
