using Mc.HF.ContractModels;
using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Config;
using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder
{
    /// <summary>
    /// 通联储值卡充值任务
    /// </summary>
    public class ThirdAllinPayOrderTaskService
    {
        #region GetInstance
        private static Lazy<ThirdAllinPayOrderTaskService> _instance = new Lazy<ThirdAllinPayOrderTaskService>(() => new ThirdAllinPayOrderTaskService());
        public static ThirdAllinPayOrderTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 订单生成任务
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository thirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        /// <summary>
        /// 订单明细拓展表 仓储实例
        /// </summary>
        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        private AllinPayConfigRepository allinPayConfigRepository => RepositoryContainer.Resolve<AllinPayConfigRepository>();

        private OrderSkuMappingRepository orderSkuMappingRep => RepositoryContainer.Resolve<OrderSkuMappingRepository>();
        #endregion

        public async Task<JobResponse<string>> Job()
        {

            ThirdPartyOrderBuyTask task = thirdPartyOrderBuyTaskRep.GetOneTask(ProductSource3TP.AllinPay);
            if (task == null)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                Order order = work.OrderRep.Get(x => x.ID == task.OrderID);
                if (order == null)
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "未查询到指定订单信息");
                    return JobResponse<string>.Bad("未查询到指定订单信息");
                }

                List<OrderDetail> orderDetailList = work.OrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderMode == OrderMode.Order && x.IsAllRefund == false).ToList();

                if (orderDetailList.Count <= 0)
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "已全部退款");
                    return JobResponse<string>.Bad("已全部退款");
                }
                var config = allinPayConfigRepository.GetByMallID(order.MallID);
                if (config == null)
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "通联账号未配置");
                    return JobResponse<string>.Bad("通联账号未配置");
                }
                try
                {
                    return await OrderRecharge(work, config, order, orderDetailList, task);
                }
                catch (Exception ex)
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "失败" + ex.Message);
                    return JobResponse<string>.Bad("失败" + ex.Message);
                }

            }
        }


        /// <summary>
        /// 订单充值
        /// </summary>
        /// <param name="work"></param>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task<JobResponse<string>> OrderRecharge(UnitOfWork work, AllinPayConfig config, Order order, List<OrderDetail> orderDetailList, ThirdPartyOrderBuyTask task)
        {
            var orderDetailExpandList = orderDetailExpandRep.GetList(x => x.OrderID == order.ID).ToList();
            if (orderDetailExpandList.Count == 0)
            {
                CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "未查询到充值信息");
                return JobResponse<string>.Bad("未查询到充值信息");
            }
            var rechargeMobile = orderDetailExpandList.FirstOrDefault()?.RechargeMobile ?? "";
            if (string.IsNullOrWhiteSpace(rechargeMobile))
            {
                CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "未查询到充值手机号");
                return JobResponse<string>.Bad("未查询到充值手机号");
            }
            var rechargeAmount = orderDetailList.Sum(x => (x?.Quantity - x?.BackQuantity) * x?.Price) ?? 0;
            //if (rechargeAmount <= 0)
            //{
            //    CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "当前无充值金额");
            //    return JobResponse<string>.Bad("当前无充值金额");
            //}
            var request = new ThirdParty.Service.Impl.AllinPay.Request.MemberQueryRequest();
            request.memberId = rechargeMobile;

            var res = await MemberQueryService.GetInstance.Execute(request, config, rechargeMobile);
            if (!res.isSuccess())
            {
                var registerReq = new ThirdParty.Service.Impl.AllinPay.Request.MemberRegisterRequest();
                registerReq.mobile = rechargeMobile;
                var registerRes = await MemberRegisterService.GetInstance.Execute(registerReq, config, rechargeMobile);
                if (!registerRes.isSuccess())
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "会员注册失败:" + registerRes.msg);
                    OrderHistoryService.GetInstance.AddOneOrderHistory(order.ID, 0, "后台任务系统", $"通联充值-会员注册失败，原因: {registerRes.msg}", OrderOperateType.Order_Create_3tp);
                    return JobResponse<string>.Bad("会员注册失败:" + registerRes.msg);
                }
            }
            var sendReq = new ThirdParty.Service.Impl.AllinPay.Request.CouponSendRequest();
            sendReq.orderId = order.OrderNo;
            sendReq.shopId = config.ShopID;
            sendReq.memberId = rechargeMobile;
            sendReq.couponTemplateId = orderDetailList.FirstOrDefault().ProductCode.Trim();
            sendReq.operUserId = config.CashierID;
            sendReq.num = (orderDetailList.Sum(x => (x?.Quantity - x?.BackQuantity) ?? 0)).ToString();
            //sendReq.initAmount = Convert.ToInt64(rechargeAmount * 100);

            var rechargeRes = await CouponSendService.GetInstance.Execute(sendReq, config, rechargeMobile);
            if (!rechargeRes.isSuccess())
            {
                CompleteTask(work, order, ThirdPartyOrderStatus.CreateFailed, task, OrderBuyTaskStatus.Failed, "发券失败:" + rechargeRes.msg);
                OrderHistoryService.GetInstance.AddOneOrderHistory(order.ID, 0, "后台任务系统", $"通联充值-发券失败，原因: {rechargeRes.msg}", OrderOperateType.Order_Create_3tp);
                return JobResponse<string>.Bad("充值失败:" + rechargeRes.msg);
            }
            CompleteTask(work, order, ThirdPartyOrderStatus.Payed, task, OrderBuyTaskStatus.Completed, "充值成功");//全部创建成功后，设置任务完成
            AddSkuMappings(work, order, rechargeRes.currentData, rechargeAmount, rechargeMobile);

            return JobResponse<string>.Ok("执行成功");
        }

        private void AddSkuMappings(UnitOfWork work, Order order, ThirdParty.Service.Impl.AllinPay.Response.CouponSendModel currentData, decimal amount, string rechargeMobile)
        {
            var orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == order.ID && x.Status == Status.Normal && x.OrderMode == OrderMode.Order).ToList();
            List<OrderSkuMapping> successCreated3TPOrders = new List<OrderSkuMapping>();
            foreach (var item in orderDetails)
            {
                successCreated3TPOrders.Add(new OrderSkuMapping()
                {
                    OrderID = order.ID,
                    OrderDetailID = item.ID,
                    ThirdPartyOrderNo = currentData.list[0].couponNo,
                    ParentTPOrderNo = currentData.tranNo,
                    ThirdPartySkuID = 0,
                    ThirdPartyOrderStatus = ThirdPartyOrderStatus.Payed,
                    ReceivableAmount = (item.Quantity - item.BackQuantity) * item.Price,
                    ProductSource3TP = order.ProductSource3TP,
                });
            }
            orderSkuMappingRep.InsertBatch(successCreated3TPOrders);
        }


        /// <summary>
        /// 任务完成
        /// </summary>
        /// <param name="order"></param>
        /// <param name="tpOrderStatus"></param>
        /// <param name="task"></param>
        /// <param name="orderBuyTaskStatus"></param>
        /// <param name="tpOrderStatusMsg"></param>
        public void CompleteTask(UnitOfWork work, Order order, ThirdPartyOrderStatus tpOrderStatus, ThirdPartyOrderBuyTask task, Enum.OrderBuyTaskStatus orderBuyTaskStatus, string msg)
        {
            ///最后一次执行时，设置订单状态
            if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed || (orderBuyTaskStatus == OrderBuyTaskStatus.Failed && task.ExcuteCount == 2))
            {
                if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed)
                {
                    order.OrderStatus = OrderStatus.Accepted;//全部支付成功后，订单状态为已受理
                }
                //设置订单状态
                order.ThirdPartyOrderStatus = tpOrderStatus;
                order.ThirdPartyOrderStatusMsg = msg;
                work.OrderRep.UpdateOrder(order.ID, order.OrderStatus, order.ThirdPartyOrderStatus, msg);

                work.Save();
            }
            if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed)
            {
                OrderNewService.GetInstance.CompleteOrder(work, order);
            }

            //设置任务状态
            thirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, orderBuyTaskStatus, msg);
        }
    }
}
