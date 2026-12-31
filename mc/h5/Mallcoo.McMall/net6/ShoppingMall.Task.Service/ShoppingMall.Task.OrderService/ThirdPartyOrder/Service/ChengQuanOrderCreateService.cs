using Mc.HF.ContractModels;
using Mc.Mall.Enum;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;
using ShoppingMall.Entity;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Enum;
using ShoppingMall.Enum.other;
using ShoppingMall.General.GeneralService;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.ChengQuan;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder.Service
{
    /// <summary>
    /// 橙券订单创建
    /// </summary>
    public class ChengQuanOrderCreateService : ThirdOrderCreateAbstract
    {
        #region GetInstance
        private static Lazy<ChengQuanOrderCreateService> _instance = new Lazy<ChengQuanOrderCreateService>(() => new ChengQuanOrderCreateService());
        public static ChengQuanOrderCreateService GetInstance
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

        private CQOrderNotifyTaskRepository cqOrderNotifyTaskRep => RepositoryContainer.Resolve<CQOrderNotifyTaskRepository>();


        #endregion


        protected override int CashPlatformID => SettlementConfig.CashPlatformID;
        protected override int CashBusinessID => SettlementConfig.CashBusinessID_ChengQuan;

        protected override string ISPNOChengQuan => SettlementConfig.ISPNOChengQuan;


        /// <summary>
        /// 充值逻辑
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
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
            if (order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Fulu_RechargFail || order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Fulu_Recharging || order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Fulu_RechargSuccess)
            {
                //订单已处理 无需重复处理
                ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, OrderBuyTaskStatus.Completed, "订单已处理 无需重复处理");
                return JobResponse<string>.Bad($"订单已处理 无需重复处理-{order.OrderNo}");
            }

            var orderExpand = orderExpandRepo.GetByOrderID(order.ID) ?? new OrderExpand();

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
                orderExpandRepo.UpdateBudgetControl(order.ID, true, (double)amount);
            }
            if (orderDetail.ProductPlatform == ProductPlatformEnum.ChengQuan_Tel)
            {
                var request = new CQTelSubmitRequest();
                request.price = Convert.ToInt32(orderDetail.MarketPrice * 100);
                request.order_no = order.OrderNo;
                request.notify_url = ChengQuanBaseConfig.Notify_Url;
                request.recharge_number = orderExpand.Recharge.RechargeNumger;

                var res = await CQTelSubmitService.GetInstance.Execute(request, order.MallID, order.OrderNo);

                //结果处理
                await HandleResult(order, orderDetail, orderExpand, task, res.code, res.data?.state ?? "", res.data?.consume_amount ?? 0, res.message);
            }
            else if (orderDetail.ProductPlatform == ProductPlatformEnum.ChengQuan_Direct)
            {
                var request = new CQDirectSubmitRequest();

                int.TryParse(orderDetail.ProductSpecCode, out int productId);
                request.product_id = productId;
                request.order_no = order.OrderNo;
                request.amount = orderDetail.Quantity;
                request.recharge_number = orderExpand?.Recharge?.RechargeNumger ?? "";
                request.notify_url = ChengQuanBaseConfig.Notify_Url;

                var res = await CQDirectSubmitService.GetInstance.Execute(request, order.MallID, order.OrderNo);

                //结果处理
                await HandleResult(order, orderDetail, orderExpand, task, res.code, res.data?.state ?? "", res.data?.consume_amount ?? 0, res.message);
            }
            else
            {
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Completed, "执行失败，商品类型错误");
                return JobResponse<string>.Bad("执行失败，商品类型错误");
            }



            return JobResponse<string>.Ok("");
        }

        /// <summary>
        /// 订单结果处理
        /// </summary>
        /// <param name="work"></param>
        /// <param name="order"></param>
        /// <param name="task"></param>
        /// <param name="resultCode"></param>
        /// <param name="status"></param>
        /// <param name="consumeAmount"></param>
        /// <param name="resMsg"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task HandleResult(Order order, OrderDetail orderDetail, OrderExpand orderExpand, ThirdPartyOrderBuyTask task, int resultCode, string status, decimal consumeAmount, string resMsg)
        {
            if (resultCode == ChengQuanBaseConfig.Success_Code)
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    await UpdateOrderStatus(order, orderDetail, orderExpand, task, status, consumeAmount);
                    work.Save();
                }

                return;
            }
            if (ChengQuanBaseConfig.ReTryCodeList.Contains(resultCode))
            {
                CompleteTask(order, ThirdPartyOrderStatus.UnCreated, task, OrderBuyTaskStatus.Failed, "充值失败需重试");
                // 失败提醒
                Loger.GetInstance.LogError($"橙券订单创建失败-{order.OrderNo}:【{resultCode}】{resMsg}");
                return;
            }
            if (ChengQuanBaseConfig.QueryOrderCodeList.Contains(resultCode) || resultCode == -1)
            {
                //对接方提示3s之后查看确认订单信息,保险起见给10s后查询
                var queryTask = new ChengQuanOrderNotifyTask();

                queryTask.AppID = ChengQuanBaseConfig.App_Id;
                queryTask.OrderNo = order.OrderNo;
                queryTask.NeedReCreateOrder = true;
                queryTask.ExecuteTime = DateTime.Now.AddSeconds(10);
                cqOrderNotifyTaskRep.Insert(queryTask);

                //设置任务状态
                ThirdPartyOrderBuyTaskRep.SetTaskStatus(task.ID, OrderBuyTaskStatus.Completed, "接口状态异常，需查询订单详情后确认");

                return;

                //需查询订单 ，如不存在 则订单没有创建成功，存在看订单状态
                //var queryRes = await CQGetOrderService.GetInstance.Execute(new CQGetOrderRequest { order_no = order.OrderNo }, order.MallID, order.OrderNo);
                //if (queryRes.code != ChengQuanBaseConfig.Success_Code)
                //{
                //    //任务重试
                //    CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "充值失败需重试");
                //    Loger.GetInstance.LogError($"橙券订单创建失败-{order.OrderNo}:【{queryRes.code}】{queryRes.message}");
                //}
                //else
                //{
                //    UpdateOrderStatus(work, order, orderDetail, orderExpand, task, queryRes.data.state, queryRes.data.consume_amount);
                //}
            }
            else
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //失败处理
                    await UpdateOrderStatus(order, orderDetail, orderExpand, task, "FAILURE", consumeAmount);
                    work.Save();
                }
            }
        }

        /// <summary>
        /// 订单状态更新
        /// </summary>
        /// <param name="work"></param>
        /// <param name="order"></param>
        /// <param name="task"></param>
        /// <param name="state"></param>
        /// <param name="consumeAmount"></param>
        private async System.Threading.Tasks.Task UpdateOrderStatus(Order order, OrderDetail orderDetail, OrderExpand orderExpand, ThirdPartyOrderBuyTask task, string state, decimal consumeAmount)
        {
            if (state == "RECHARGE")
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "异步创建任务", ThirdPartyOrderStatus.Fulu_Recharging, "", "充值中");
                }
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_Recharging, task, OrderBuyTaskStatus.Completed, "充值中");
                //记录订单返回扣款金额
                orderExpandRepo.UpdateOne(x => x.OrderID == order.ID, x => x.Set(t => t.UpstreamConsume, consumeAmount));
                return;
            }
            if (state == "SUCCESS")
            {
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargSuccess, task, OrderBuyTaskStatus.Completed, "充值成功");
                orderExpandRepo.UpdateOne(x => x.OrderID == order.ID, x => x.Set(t => t.UpstreamConsume, consumeAmount));
                //订单交易成功
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderRep.UpdateOrderComplete(order.ID, 0, "订单创建任务", ThirdPartyOrderStatus.Fulu_RechargSuccess, OrderStatus.Accepted, LogisticsStatus.Received, DateTime.Now);
                }
                //添加消息池
                AddMsgPool(order, orderDetail, orderExpand, 20);
                return;
            }
            if (state == "FAILURE")
            {
                CompleteTask(order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Completed, "充值失败");

                // 订单取消  
                try
                {
                    var res = await CancelOrRefund(order, orderDetail, orderExpand);
                    if (res.Code != 1 && order.DataSource == 0)
                    {
                        Loger.GetInstance.LogError($"橙券订单取消失败-{order.OrderNo}:【{res.Code}】{res.Message}");
                    }
                    else if (res.Code != 1 && order.DataSource > 0)
                    {
                        Loger.GetInstance.LogError($"京东菁选自动退款失败-{order.OrderNo}:【{res.Code}】{res.Message}");
                    }
                }
                catch (Exception ex)
                {
                    Loger.GetInstance.LogError($"橙券订单取消失败-{order.OrderNo}:{ex.Message}");
                }

            }

            Loger.GetInstance.LogError($"橙券订单创建失败--{order.OrderNo}");
        }


        /// <summary>
        ///指定订单状态变更添加消息池
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        //public void AddMsgPool(Order order, OrderDetail orderDetail, OrderExpand orderExpand, int state)
        //{
        //    if (order.ProductSource3TP != ProductSource3TP.ChengQuan)
        //    {
        //        return;
        //    }
        //    if (string.IsNullOrWhiteSpace(orderExpand.DownstreamOrderNo))
        //    {
        //        Loger.GetInstance.LogInfo($"橙券订单取消未获取到业务单号,需重新添加到消息池");
        //        return;
        //    }
        //    var content = Newtonsoft.Json.JsonConvert.SerializeObject(new CQOrderMsgModel(orderExpand.DownstreamOrderNo, (int)orderDetail!.ProductPlatform, state));
        //    MsgPoolService.GetInstance.AddOrderMsg(SubMessageType.ORDER_RECHARGE_RESULT, orderExpand.DownstreamOrderNo, content, order.ProductSource3TP, order.MallID);
        //}
    }
}
