using Mc.HF.ContractModels;
using Mc.Mall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Fulu;
using ShoppingMall.Task.OrderService.ThirdPartyOrder.Service;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.ChengQuan;
using ShoppingMall.Task.Repository.Fulu;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan;
using ShoppingMall.Enum;
using ShoppingMall.Enum.other;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Web.Util;
using Mc.Mall.Code;

namespace ShoppingMall.Task.OrderService.ChengQuan
{
    /// <summary>
    /// 橙券相关
    /// </summary>
    public class ChengQuanService
    {
        #region GetInstance
        private static Lazy<ChengQuanService> _instance = new Lazy<ChengQuanService>(() => new ChengQuanService());
        public static ChengQuanService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private CQOrderNotifyTaskRepository cqOrderNotifyTaskRep => RepositoryContainer.Resolve<CQOrderNotifyTaskRepository>();

        /// <summary>
        /// 订单拓展信息
        /// </summary>
        private OrderExpandRepository orderExpandRepo => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 第三方订单自主创建任务
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository thirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        #endregion


        /// <summary>
        /// 订单结果通知
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> HandelOrderNotify()
        {

            var tasks = cqOrderNotifyTaskRep.GetBatchWait(3, 3);
            if (tasks.Count == 0)
            {
                return JobResponse.Ok("暂无可执行任务");
            }
            var orderNos = tasks.Select(x => x.OrderNo).ToList();
            List<Order> orders = new List<Order>();
            List<OrderDetail> orderDetails = new List<OrderDetail>();

            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetList(x => orderNos.Contains(x.OrderNo)).ToList();
                orderDetails = work.OrderDetailRep.GetList(x => orderNos.Contains(x.OrderNo) && x.Status == Status.Normal && x.OrderMode == Enum.OrderMode.Order).ToList();
            }
            var orderIds = orders.Select(x => x.ID).ToList();
            var orderExpandList = orderExpandRepo.GetList(x => orderIds.Contains(x.OrderID), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            foreach (var task in tasks)
            {
                var order = orders.FirstOrDefault(x => x.OrderNo == task.OrderNo);
                if (order == null)
                {
                    cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "未查询到订单信息");
                    continue;
                }
                var orderDetail = orderDetails.FirstOrDefault(x => x.OrderID == order.ID);
                var orderExpand = orderExpandList.FirstOrDefault(x => x.OrderID == order.ID) ?? new OrderExpand();
                if (string.IsNullOrWhiteSpace(task.OrderStatus))
                {
                    await HandleError(task, order, orderDetail, orderExpand);
                    continue;
                }

                if (task.OrderStatus == "SUCCESS" && order.ThirdPartyOrderStatus == Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess)
                {
                    cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理 无需处理");
                    continue;
                }

                if (task.OrderStatus == "SUCCESS")
                {
                    order.ThirdPartyOrderStatus = Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess;
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        OrderNewService.GetInstance.CompleteOrder(work, order);
                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "第三方通知", Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess, "", thirdOrderStatusMsg: "充值成功");
                    }

                    cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理成功");

                    //确认使用清结算中心资金池
                    await CallSettlementEnsure(order, TransactionStatus.Ensure);
                    //添加消息
                    ChengQuanOrderCreateService.GetInstance.AddMsgPool(order, orderDetail, orderExpand, 20);
                    continue;
                }

                if (task.OrderStatus == "FAILURE" && order.ThirdPartyOrderStatus == Enum.ThirdPartyOrderStatus.Fulu_RechargFail)
                {
                    cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理 无需处理");
                    continue;
                }
                if (task.OrderStatus == "FAILURE")
                {
                    order.ThirdPartyOrderStatus = Enum.ThirdPartyOrderStatus.Fulu_RechargFail;

                    try
                    {
                        //走开放平台 进入的订单 DataSource==0
                        if (order.DataSource == 0)
                        {
                            var res = ShoppingMall.Service.Client.APIClient.GetInstance.OrderCancel(new ContractModel.OrderModel.CancelOrderRequest
                            {
                                MallID = order.MallID,
                                OrderTradeID = order.OrderTradeID,
                                Operator = "第三方通知",
                                OperatorID = 1
                            });
                            if (res.Code != 1)
                            {
                                Loger.GetInstance.LogError($"橙券订单取消失败-{order.OrderNo}:【{res.Code}】{res.Message}");
                                cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "订单取消失败");
                                continue;
                            }
                        }
                        else
                        {
                            var request = new AutoRefundRequest()
                            {
                                MallID = order.MallID,
                                ShopID = order.ShopID,
                                UID = order.UID,
                                UName = "充值失败",
                                OrderID = order.ID,
                                OrderDetailID = orderDetail.ID,
                                BackQuantity = orderDetail.Quantity - orderDetail.BackQuantity,
                                ReturnNote = "",
                                ReturnReason = "充值失败，系统自动退款",
                                IsForce = true,
                                Timestamp = DateTime.UtcNow.ToString(),
                            };
                            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

                            var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
                            if (result.Code != (int)CodeEnum.Success)
                            {
                                Loger.GetInstance.LogError($"橙券订单自动退款失败-{order.OrderNo}:【{result.Code}】{result.Message}");
                                cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "订单自动退款");
                                continue;
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError($"橙券订单取消/自动退款失败-{order.OrderNo}:{ex.Message}");
                    }

                    using (UnitOfWork work = new UnitOfWork())
                    {
                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "第三方通知", Enum.ThirdPartyOrderStatus.Fulu_RechargFail, "", thirdOrderStatusMsg: "充值失败");
                    }

                    //回滚占用的清结算中心资金池
                    await CallSettlementEnsure(order, TransactionStatus.RollBack);

                    cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理成功");

                    //添加消息 订单取消后会添加消息
                    //ChengQuanOrderCreateService.GetInstance.AddMsgPool(order, orderDetail, orderExpand,30);
                }
            }

            return JobResponse.Ok("执行成功");
        }

        private async System.Threading.Tasks.Task HandleError(ChengQuanOrderNotifyTask task, Order? order, OrderDetail? orderDetail, OrderExpand orderExpand)
        {
            //需查询订单 ，如不存在 则订单没有创建成功，存在看订单状态
            var queryRes = await CQGetOrderService.GetInstance.Execute(new CQGetOrderRequest { order_no = order.OrderNo }, order.MallID, order.OrderNo);
            //订单保存在
            if (queryRes.code == ChengQuanBaseConfig.OrderNotExist && task.NeedReCreateOrder)
            {
                SaveThirdOrderTask(order);
                cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "订单未查询--重新添加异步创建订单任务");
                return;
            }
            if (queryRes.code == ChengQuanBaseConfig.Success_Code)
            {
                decimal consumeAmount = queryRes.data.consume_amount;
                if (queryRes.data.state == "RECHARGE")
                {
                    //记录订单返回扣款金额
                    orderExpandRepo.UpdateOne(x => x.OrderID == order.ID, x => x.Set(t => t.UpstreamConsume, consumeAmount));
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "订单查询任务", ThirdPartyOrderStatus.Fulu_Recharging, "", "充值中");
                    }
                    cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "查询订单--充值中");
                    return;

                }

                if (queryRes.data.state == "SUCCESS")
                {
                    orderExpandRepo.UpdateOne(x => x.OrderID == order.ID, x => x.Set(t => t.UpstreamConsume, consumeAmount));
                    //订单交易成功
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        work.OrderRep.UpdateOrderComplete(order.ID, 0, "订单查询任务", ThirdPartyOrderStatus.Fulu_RechargSuccess, OrderStatus.Accepted, LogisticsStatus.Received, DateTime.Now);
                    }
                    ChengQuanOrderCreateService.GetInstance.AddMsgPool(order, orderDetail, orderExpand, 20);
                }
                else if (queryRes.data.state == "FAILURE")
                {
                    //订单交易成功
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "订单查询任务", ThirdPartyOrderStatus.Fulu_RechargFail, "", "充值失败");
                    }
                }
                else
                {
                    Loger.GetInstance.LogError($"橙券订单查询状态异常:{order.OrderNo}【{queryRes.data.state}】");
                }
                cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "订单查询到--已处理");
                return;
            }
            else
            {
                cqOrderNotifyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "等下次处理");
                return;
            }
        }



        /// <summary>
        ///添加异步充值任务
        /// </summary>
        /// <param name="order"></param>
        private void SaveThirdOrderTask(Order order)
        {
            ThirdPartyOrderBuyTask tpobTask = new ThirdPartyOrderBuyTask()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ProductSource3TPP = ProductSource3TP.ChengQuan,
                CreatorID = order.UID,
                Creator = order.UserName,
                CreateTime = DateTime.Now,
            };
            tpobTask.CreatorID = tpobTask.UpdatorID = order.UID;
            tpobTask.Creator = tpobTask.Updator = order.UserName;
            tpobTask.CreateTime = tpobTask.UpdateTime = DateTime.Now;
            thirdPartyOrderBuyTaskRep.Insert(tpobTask);
        }



        /// <summary>
        /// 调用清结算中心资金预占用结果确认接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="tStatus"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task CallSettlementEnsure(Order order, TransactionStatus tStatus)
        {
            //只有公共库福禄商品需要处理
            if (order.ProductSource3TP != Enum.ProductSource3TP.ChengQuan)
            {
                return;
            }

            MallSettlementEnsureRequest ensureRequest = new MallSettlementEnsureRequest()
            {
                MallID = order.MallID,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = SettlementConfig.CashBusinessID_ChengQuan,
                PreType = PreType.Use,
                RefID = order.OrderNo,
                TransactionStatus = tStatus
            };
            await MallSettlementEnsureService.GetInstance.Execute(ensureRequest, order.MallID, order.OrderNo);
        }
    }
}
