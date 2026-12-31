using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;
using ShoppingMall.Enum.other;
using ShoppingMall.General.GeneralService;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Task.Repository.JD;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.Entity.Task;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Response;
using Org.BouncyCastle.Ocsp;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Web.Util;
using ShoppingMall.Task.Repository.ThirdPlatform;
using ShoppingMall.Entity.ThirdPlatform;
using Mc.Mall.Code;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder.Service
{
    /// <summary>
    /// 京东菁选订单创建
    /// </summary>
    public class JDJingXuanOrderCreateService : ThirdOrderCreateAbstract
    {
        #region GetInstance
        private static Lazy<JDJingXuanOrderCreateService> _instance = new Lazy<JDJingXuanOrderCreateService>(() => new JDJingXuanOrderCreateService());
        public static JDJingXuanOrderCreateService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 订单拓展表
        /// </summary>
        private OrderExpandRepository orderExpandRepo => RepositoryContainer.Resolve<OrderExpandRepository>();

        private OrderSkuMappingRepository orderSkuMappingRepo => RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        private JDJXOrderQueryTaskRepository jDJXOrderQueryTaskRepo => RepositoryContainer.Resolve<JDJXOrderQueryTaskRepository>();

        /// <summary>
        /// 第三方异步交互退单任务表 仓储
        /// </summary>
        private ThirdPartyAfsOrderTaskRepository thirdPartyAfsOrderTaskRep => RepositoryContainer.Resolve<ThirdPartyAfsOrderTaskRepository>();

        /// <summary>
        /// 订单扩展表仓储
        /// </summary>
        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        private JDJingXuanOrderQueryTaskRepository jdJingXuanOrderQueryTaskRep => RepositoryContainer.Resolve<JDJingXuanOrderQueryTaskRepository>();


        #endregion

        #region 清结算中心配置

        protected override int CashPlatformID => SettlementConfig.CashPlatformID;
        protected override int CashBusinessID => SettlementConfig.CashBusinessID_ChengQuan;

        protected override string ISPNOChengQuan => SettlementConfig.ISPNOChengQuan;

        #endregion

        public override async Task<JobResponse<string>> CreateOrder(ThirdPartyOrderBuyTask task)
        {
            Order order = null;
            OrderDetail orderDetail = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == task.OrderID);
                if (order != null)
                {
                    //当前一笔订单仅有一个商品
                    orderDetail = work.OrderDetailRep.Get(x => x.OrderID == order.ID && x.Status == Status.Normal && x.OrderMode == OrderMode.Order);
                }
            }

            if (order == null)
            {
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "未查询到指定订单信息");
                return JobResponse<string>.Bad("未查询到指定订单信息");
            }
            if (order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Fulu_Recharging || order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Fulu_RechargSuccess)
            {
                //订单已处理 无需重复处理
                ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, OrderBuyTaskStatus.Completed, "订单已处理 无需重复处理");
                return JobResponse<string>.Bad($"订单已处理 无需重复处理-{order.OrderNo}");
            }

            var orderExpand = orderExpandRepo.GetByOrderID(order.ID) ?? new OrderExpand();

            if (orderDetail.ProductPlatform != ProductPlatformEnum.JDPlus_Direct)
            {
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "执行失败，商品类型错误");
                return JobResponse<string>.Bad("执行失败，商品类型错误");
            }
            //走开发平台进入的订单无DataSource
            if (order.DataSource > 0 && !orderExpand.OpenBudgetControl)
            {
                if (!orderDetail.CostPrice.HasValue)
                {
                    return JobResponse<string>.Bad($"订单无成本价-{order.OrderNo}");
                }
                decimal amount = orderDetail.CostPrice.Value * orderDetail.Quantity;
                var preResponse = await CallSettlementPre(order.MallID, order.OrderNo, order.UID, order.UserName, amount, PreType.Use);
                if (preResponse.Code != (int)Code.CodeEnum.Success)
                {
                    CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "清结算中心资金占用失败：" + preResponse.Msg);
                    return JobResponse<string>.Bad("清结算中心资金占用失败：" + preResponse.Msg);
                }
                //标记为该订单做过预算控制
                orderExpandRep.UpdateBudgetControl(order.ID, true, (double)amount);
            }

            var request = new JDJXSubmitOrderRequest();
            request.orgNo = JDJingXuanBaseConfig.OrgNo;
            request.secOrgNo = JDJingXuanBaseConfig.OrgNo;
            request.systemId = JDJingXuanBaseConfig.SystemId;
            request.projectId = JDJingXuanBaseConfig.ProjectId;
            request.poolId = JDJingXuanBaseConfig.PoolId;

            request.requestId = order.OrderNo + DateTime.Now.ToString("yyyyMMddHHmmss");
            request.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
            request.userId = orderExpand.Recharge.RechargeNumger;
            request.packageNo = orderDetail.ProductCode;
            request.itemNo = orderDetail.ProductSpecCode;
            request.mobile = orderExpand.Recharge.RechargeNumger;
            request.count = orderDetail.Quantity;
            request.orderNo = order.OrderNo;
            request.sumPayAmount = "0";

            var res = await JDJXSubmitOrderService.GetInstance.Execute(request, order.MallID, order.OrderNo);

            //结果处理
            await HandleResult(order, orderDetail, orderExpand, task, res);



            return JobResponse<string>.Ok("");
        }

        /// <summary>
        /// 结果处理
        /// </summary>
        /// <param name="work"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderExpand"></param>
        /// <param name="task"></param>
        /// <param name="res"></param>
        private async System.Threading.Tasks.Task HandleResult(Order order, OrderDetail orderDetail, OrderExpand orderExpand, ThirdPartyOrderBuyTask task, JDJXBaseResponse<JDJXSubmitOrderModel> res)
        {

            if (JDJingXuanBaseConfig.ExistCodes.Contains(res.status))
            {

                //添加查询任务
                jdJingXuanOrderQueryTaskRep.Insert(new Entity.ThirdPlatform.JDJingXuanOrderQueryTask(order.MallID, order.OrderNo, order.ID, 1));
                //设置任务状态
                ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, OrderBuyTaskStatus.Completed, "接口状态异常，需查询订单详情后确认");
                return;
            }
            //失败但可重试
            if (JDJingXuanBaseConfig.CanRetryCodes.Contains(res.status))
            {
                CompleteTask(order, ThirdPartyOrderStatus.UnCreated, task, OrderBuyTaskStatus.Failed, "充值失败需重试");
                // 失败提醒
                Loger.GetInstance.LogError($"京东菁选订单创建失败-{order.OrderNo}:【{res.status}】{res.message}");
                return;
            }

            if (JDJingXuanBaseConfig.SuccessCodes.Contains(res.status))
            {
                await UpdateOrderStatus( order, orderDetail, orderExpand, task, res.data);
                return;
            }
            //充值失败
            CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Completed, "充值失败");
            //订单取消
            await CancelOrder(order, orderDetail, orderExpand);
            return;
        }

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderExpand"></param>
        private async System.Threading.Tasks.Task CancelOrder(Order order, OrderDetail orderDetail, OrderExpand orderExpand)
        {
            // 订单取消  
            try
            {
                var res = await CancelOrRefund(order, orderDetail, orderExpand);
                if (order.DataSource == 0 && res.Code != 1)
                {
                    Loger.GetInstance.LogError($"京东菁选订单取消失败-{order.OrderNo}:【{res.Code}】{res.Message}");
                }
                else if (res.Code != (int)CodeEnum.Success)
                {
                    Loger.GetInstance.LogError($"京东菁选自动退款失败-{order.OrderNo}:【{res.Code}】{res.Message}");
                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"京东菁选订单取消/自动退失败-{order.OrderNo}:{ex.Message}");
            }
            Loger.GetInstance.LogError($"京东菁选订单创建失败--{order.OrderNo}");
        }

        /// <summary>
        /// 订单状态更新
        /// </summary>
        /// <param name="work"></param>
        /// <param name="order"></param>
        /// <param name="task"></param>
        /// <param name="state"></param>
        /// <param name="consumeAmount"></param>
        private async System.Threading.Tasks.Task UpdateOrderStatus(Order order, OrderDetail orderDetail, OrderExpand orderExpand, ThirdPartyOrderBuyTask task, JDJXSubmitOrderModel data)
        {
            //成功
            if (data.orderStatus == 3)
            {
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargSuccess, task, OrderBuyTaskStatus.Completed, "充值成功");
                SaveThirdOrder(order, orderDetail, data, ThirdPartyOrderStatus.Fulu_RechargSuccess);
                //订单交易成功
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.UpdateOrderComplete(order.ID, 0, "订单创建任务", ThirdPartyOrderStatus.Fulu_RechargSuccess, OrderStatus.Accomplished, LogisticsStatus.Received, DateTime.Now);
                    work.Save();
                }
                //添加消息池
                AddMsgPool(order, orderDetail, orderExpand, 20);
                return;
            }
            //失败
            if (data.orderStatus == 4)
            {
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Completed, "充值失败");
                SaveThirdOrder(order, orderDetail, data, ThirdPartyOrderStatus.Fulu_RechargFail);

                // 订单取消  
                await CancelOrder(order, orderDetail, orderExpand);
                return;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                //其它的状态 需要更具订单详情接口确认
                work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "异步创建任务", ThirdPartyOrderStatus.Fulu_Recharging, "", "充值中");
                work.Save();
            }
            CompleteTask(order, ThirdPartyOrderStatus.Fulu_Recharging, task, OrderBuyTaskStatus.Completed, "充值中");
            // 添加轮询查询任务
            jdJingXuanOrderQueryTaskRep.Insert(new JDJingXuanOrderQueryTask(order.MallID, order.OrderNo, order.ID, 1));
            SaveThirdOrder(order, orderDetail, data, ThirdPartyOrderStatus.Fulu_Recharging);
            return;

        }

        /// <summary>
        /// 添加保存第三方订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="data"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        public void SaveThirdOrder(Order order, OrderDetail orderDetail, JDJXSubmitOrderModel data, ThirdPartyOrderStatus thirdPartyOrderStatus)
        {
            data = data ?? new JDJXSubmitOrderModel();
            var orderSkuMap = orderSkuMappingRepo.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (orderSkuMap == null)
            {
                orderSkuMappingRepo.Insert(new OrderSkuMapping()
                {
                    OrderDetailID = orderDetail.ID,
                    OrderID = order.ID,
                    ProductSource3TP = ProductSource3TP.JDJingXuan,
                    ThirdPartyOrderNo = data.useOrderNo,
                    ParentTPOrderNo = data.jccaOrderNo,
                    ThirdPartyOrderStatus = thirdPartyOrderStatus,
                });
                return;
            }
            orderSkuMappingRepo.UpdateOne(x => x.ID == orderSkuMap.ID, x => x.Set(t => t.ThirdPartyOrderStatus, thirdPartyOrderStatus));
            if (!string.IsNullOrWhiteSpace(data.useOrderNo))
            {
                orderSkuMappingRepo.UpdateOne(x => x.ID == orderSkuMap.ID, x => x.Set(t => t.ThirdPartyOrderNo, data.useOrderNo));
            }
            if (!string.IsNullOrWhiteSpace(data.jccaOrderNo))
            {
                orderSkuMappingRepo.UpdateOne(x => x.ID == orderSkuMap.ID, x => x.Set(t => t.ParentTPOrderNo, data.jccaOrderNo));
            }
        }



        /// <summary>
        ///指定订单状态变更添加消息池
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        //public void AddMsgPool(Order order, OrderDetail orderDetail, OrderExpand orderExpand, int state)
        //{
        //    if (order.ProductSource3TP != ProductSource3TP.JDJingXuan)
        //    {
        //        return;
        //    }
        //    if (string.IsNullOrWhiteSpace(orderExpand.DownstreamOrderNo))
        //    {
        //        Loger.GetInstance.LogError($"京东菁选订单取消未获取到业务单号,需重新添加到消息池");
        //        return;
        //    }
        //    var content = Newtonsoft.Json.JsonConvert.SerializeObject(new CQOrderMsgModel(orderExpand.DownstreamOrderNo, (int)orderDetail!.ProductPlatform, state));
        //    MsgPoolService.GetInstance.AddOrderMsg(SubMessageType.ORDER_RECHARGE_RESULT, orderExpand.DownstreamOrderNo, content, order.ProductSource3TP, order.MallID);
        //}


        /// <summary>
        /// 订单查询任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> HandelOrderQuery()
        {
            var tasks = jDJXOrderQueryTaskRepo.GetBatchWait(3, 6);
            if (tasks.Count == 0)
            {
                return JobResponse.Ok("暂无可执行任务");
            }
            var orderNos = tasks.Select(x => x.OrderNo).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var orders = work.OrderRep.GetList(x => orderNos.Contains(x.OrderNo)).ToList();
                var orderDetails = work.OrderDetailRep.GetList(x => orderNos.Contains(x.OrderNo) && x.Status == Status.Normal && x.OrderMode == Enum.OrderMode.Order).ToList();
                var orderIds = orders.Select(x => x.ID).ToList();
                var orderExpandList = orderExpandRepo.GetList(x => orderIds.Contains(x.OrderID), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                var orderSkuMapList = orderSkuMappingRepo.GetList(x => orderIds.Contains(x.OrderID), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                foreach (var task in tasks)
                {
                    var order = orders.FirstOrDefault(x => x.OrderNo == task.OrderNo);
                    if (order == null)
                    {
                        jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "未查询到订单信息");
                        continue;
                    }
                    if (order.ThirdPartyOrderStatus == Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess)
                    {
                        jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理 无需处理");
                        continue;
                    }
                    var orderDetail = orderDetails.FirstOrDefault(x => x.OrderID == order.ID);
                    var orderExpand = orderExpandList.FirstOrDefault(x => x.OrderID == order.ID);
                    var orderSkuMap = orderSkuMapList.FirstOrDefault(x => x.OrderID == order.ID);
                    if (orderSkuMap == null)
                    {
                        jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "未查询到订单skumap信息");
                        continue;
                    }

                    var request = new JDJXQueryPackageOrderRequest
                    {
                        orderNo = order.OrderNo,
                        jccaOrderNo = orderSkuMap.ParentTPOrderNo,
                        requestId = order.OrderNo + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        userId = orderExpand.Recharge.RechargeNumger
                    };
                    var result = await JDJXQueryPackageOrderService.GetInstance.Execute(request, order.MallID, order.OrderNo);
                    if (result.status != 200)
                    {

                        jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "处理失败", 0, DateTime.Now.AddSeconds(10));
                        Loger.GetInstance.LogError($"获取京东菁选订单详情报错：{order.OrderNo}--{result.message}");
                        continue;
                    }

                    if (result.data.orderStatus == 3)
                    {
                        order.ThirdPartyOrderStatus = Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess;
                        OrderNewService.GetInstance.CompleteOrder(work, order);
                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "第三方通知", Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess, "", thirdOrderStatusMsg: "充值成功");

                        jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理成功");

                        //确认使用清结算中心资金池
                        await CallSettlementEnsure(order.MallID, order.OrderNo, TransactionStatus.Ensure, PreType.Use);
                        //添加消息
                        AddMsgPool(order, orderDetail, orderExpand, 20);
                        continue;
                    }
                    if (result.data.orderStatus == 4)
                    {
                        order.ThirdPartyOrderStatus = Enum.ThirdPartyOrderStatus.Fulu_RechargFail;

                        try
                        {
                            var res = await CancelOrRefund(order, orderDetail, orderExpand, @operator: "任务通知");
                            if (order.DataSource == 0 && res.Code != 1)
                            {
                                Loger.GetInstance.LogError($"京东菁选订单取消失败-{order.OrderNo}:【{res.Code}】{res.Message}");
                                jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "订单取消失败");
                                continue;
                            }
                            else if (res.Code != 1)
                            {

                                Loger.GetInstance.LogError($"京东菁选订单自动退款失败-{order.OrderNo}:【{res.Code}】{res.Message}");
                                jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "订单自动退款失败");
                                continue;
                            }

                        }
                        catch (Exception ex)
                        {
                            Loger.GetInstance.LogError($"京东菁选订单取消失败-{order.OrderNo}:{ex.Message}");
                        }

                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "第三方通知", Enum.ThirdPartyOrderStatus.Fulu_RechargFail, "", thirdOrderStatusMsg: "充值失败");



                        jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理成功");


                        //添加消息
                        AddMsgPool(order, orderDetail, orderExpand, 30);
                        continue;
                    }

                    jDJXOrderQueryTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, $"处理失败,订单状态为{result.data.orderStatus}", 1, DateTime.Now.AddSeconds(30));
                    Loger.GetInstance.LogError($"获取京东菁选订单详情状态不对：{order.OrderNo}--{result.data.orderStatus}");
                    continue;
                }
            }
            return JobResponse.Ok("执行成功");
        }



        /// <summary>
        /// 退单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="returnOrder"></param>
        /// <param name="returnOrderDetail"></param>
        /// <returns></returns>
        public override async Task<JobResponse<string>> CreateRefund(ThirdPartyAfsOrderTask task, ReturnOrder returnOrder, OrderDetail returnOrderDetail)
        {
            await System.Threading.Tasks.Task.CompletedTask;
            if (returnOrder.ReturnOrderStatus != ReturnOrderStatus.Request)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, "退单状态不是申请退款状态");
            }
            OrderDetail orderDetail = null;
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == returnOrder.OrderID);
                orderDetail = work.OrderDetailRep.Get(x => x.OrderID == returnOrder.OrderID && x.ID == returnOrderDetail.SourceOrderDetailID);
            }

            var preResponse = await CallSettlementPre(returnOrder.MallID, returnOrder.RefundNo, order.UID, order.UserName, returnOrder.ReturnAmount, PreType.Use_Back);
            if (preResponse.Code != (int)Code.CodeEnum.Success)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Fail, preResponse.Msg);
            }
            OrderExpand orderExpand = orderExpandRep.GetByOrderID(task.OrderID);
            var orderSkuMap = orderSkuMappingRepo.Get(x => x.OrderID == returnOrder.OrderID && x.OrderDetailID == orderDetail.ID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var request = new JDJXRefundOrderRequest();
            request.requestId = returnOrder.RefundNo + DateTime.Now.ToString("yyyyMMddHHmmss");
            request.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
            request.useOrderNo = orderSkuMap.ThirdPartyOrderNo;
            request.orderNo = order.OrderNo;
            request.refundOrderType = "REFUNDED";
            request.itemNo = orderDetail.ProductSpecCode;
            request.userId = orderExpand.Recharge.RechargeNumger;

            var res = await JDJXRefundOrderService.GetInstance.Execute(request, returnOrder.MallID, returnOrder.RefundNo);
            //成功
            if (res.status == 200 && res.data.resultStatus == 1)
            {
                var req = new RefundNotifyRequest()
                {
                    Timestamp = DateTime.UtcNow.ToString(),
                    RefundNo = returnOrder.RefundNo,
                    TransactionId = "",
                    RefundId = "",
                    RefundTime = DateTime.Now,
                    NotifySource = Enum.NotifySource.None,
                    ErrMsg = "",
                    Success = true,
                    IsCheckLock = true,
                };
                req.Sign = SignAndValidateHelper.SignRequest(req, "shoppingmall");
                var notifyRes = ShoppingMall.Service.Client.APIClient.GetInstance.RefundNotifySigned(req);
                if (notifyRes.Code != 1)
                {
                    return TaskFinish(task.ID, Enum.Task.TaskStatus.FailNotRetry, notifyRes.Message);
                }
                await CallSettlementEnsure(returnOrder.MallID, returnOrder.RefundNo, TransactionStatus.Ensure, PreType.Use_Back);
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, "退款成功");
            }

            if (JDJingXuanBaseConfig.CanRetryCodes.Contains(res.status) || (res.status == 200 && res.data.resultStatus == 3))
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.Fail, "接口异常重试:" + res.data.resultMessage);
            }
            var rejectReq = new ContractModel.ReturnOrder.RefundOrderRejectRequest()
            {
                ReturnOrderID = returnOrder.ID,
                Reason = "不可以退",
                UpdateID = 1,
                UpdateName = "任务",
                Timestamp = DateTime.UtcNow.ToString()
            };
            if (res.data?.resultMessage != null)
            {
                rejectReq.Reason += ":" + res.data.resultMessage;
            }
            rejectReq.Sign = SignAndValidateHelper.SignRequest(rejectReq, "shoppingmall");
            var response = ShoppingMall.Service.Client.APIClient.GetInstance.RefundOrderRejectSigned(rejectReq);
            if (response.Code != 1)
            {
                return TaskFinish(task.ID, Enum.Task.TaskStatus.FailNotRetry, "订单驳回失败");
            }
            await CallSettlementEnsure(returnOrder.MallID, returnOrder.RefundNo, TransactionStatus.RollBack, PreType.Use_Back);
            return TaskFinish(task.ID, Enum.Task.TaskStatus.Success, res.message + ":" + res.data?.resultMessage ?? "");
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="taskStatus"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private JobResponse<string> TaskFinish(string taskID, Enum.Task.TaskStatus taskStatus, string msg)
        {
            thirdPartyAfsOrderTaskRep.Finish(taskID, taskStatus, msg);
            if (taskStatus == Enum.Task.TaskStatus.Success)
            {
                return JobResponse.Ok(null, msg);
            }
            else
            {
                return JobResponse.Bad(null, msg);
            }

        }


        /// <summary>
        /// 订单查询任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> QueryJob(int limit = 5)
        {
            var tasks = jdJingXuanOrderQueryTaskRep.GetList(1, limit);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂时无可执行任务");
            }
            var orderIds = tasks.Select(x => x.OrderID).ToList();
            var orderSkuMap = orderSkuMappingRepo.GetList(x => orderIds.Contains(x.OrderID), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            List<Order> orderList = new List<Order>();
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            List<OrderExpand> orderExpandList = orderExpandRep.GetList(x => orderIds.Contains(x.OrderID));
            using (UnitOfWork work = new UnitOfWork())
            {
                orderList = work.OrderRep.GetList(x => orderIds.Contains(x.ID)).ToList();
                orderDetailList = work.OrderDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.OrderMode == OrderMode.Order).ToList();
            }
            foreach (var task in tasks)
            {
                var order = orderList.FirstOrDefault(x => x.ID == task.OrderID);
                if (order.OrderStatus == OrderStatus.Accomplished || order.OrderStatus == OrderStatus.SystemClose || order.OrderStatus == OrderStatus.AuditClose)
                {
                    jdJingXuanOrderQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "已处理无需处理", 1);
                    continue;
                }
                var orderSku = orderSkuMap.FirstOrDefault(x => x.OrderID == task.OrderID);
                var request = new JDJXQueryPackageOrderRequest();
                request.orderNo = task.OrderNo;
                request.jccaOrderNo = orderSku.ParentTPOrderNo;
                request.requestId = order.OrderNo + DateTime.Now.ToString("yyyyMMddHHmmss");
                request.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
                var res = await JDJXQueryPackageOrderService.GetInstance.Execute(request, order.MallID, task.OrderNo);
                if (res.status != 200)
                {
                    jdJingXuanOrderQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "获取订单信息失败：" + res.message, 1);
                    continue;
                }
                var orderDetail = orderDetailList.FirstOrDefault(x => x.OrderID == order.ID);
                var data = res.data;
                var orderExpand = orderExpandList.FirstOrDefault(x => x.OrderID == task.OrderID);
                if (res.data.orderStatus == 3)
                {
                    using (UnitOfWork work = new UnitOfWork())
                    {

                        CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargSuccess, OrderBuyTaskStatus.Completed, "充值成功");

                        orderSkuMappingRepo.UpdateOne(x => x.ID == orderSku.ID, x => x.Set(t => t.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Fulu_RechargSuccess));

                        //订单交易成功
                        work.OrderRep.UpdateOrderComplete(order.ID, 0, "订单创建任务", ThirdPartyOrderStatus.Fulu_RechargSuccess, OrderStatus.Accomplished, LogisticsStatus.Received, DateTime.Now);
                        //添加消息池
                    }
                    AddMsgPool(order, orderDetail, orderExpand, 20);
                    continue;
                }
                if (res.data.orderStatus == 4)
                {
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargFail, OrderBuyTaskStatus.Failed, "充值失败");
                    }

                    orderSkuMappingRepo.UpdateOne(x => x.ID == orderSku.ID, x => x.Set(t => t.ThirdPartyOrderStatus, ThirdPartyOrderStatus.Fulu_RechargFail));

                    // 订单取消  
                    await CancelOrder(order, orderDetail, orderExpand);
                    continue;
                }
                jdJingXuanOrderQueryTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "获取订单状态：" + res.data.orderStatus, 0);
            }
            return JobResponse<string>.Ok($"执行成功，共执行{tasks.Count}条");

        }

        /// <summary>
        /// 任务完成操作
        /// </summary>
        /// <param name="work"></param>
        /// <param name="order"></param>
        /// <param name="tpOrderStatus"></param>
        /// <param name="orderBuyTaskStatus"></param>
        /// <param name="msg"></param>
        public void CompleteTask(UnitOfWork work, Order order, ThirdPartyOrderStatus tpOrderStatus, Enum.OrderBuyTaskStatus orderBuyTaskStatus, string msg)
        {
            ///最后一次执行时，设置订单状态
            if (orderBuyTaskStatus == OrderBuyTaskStatus.Completed || orderBuyTaskStatus == OrderBuyTaskStatus.Failed)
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
        }


    }
}
