using Mc.Mall.Code;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.Invoice;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingApi;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.PackUp
{
    public class PickUpOverDueDealWithService
    {

        #region GetInstance
        private static Lazy<PickUpOverDueDealWithService> _instance = new Lazy<PickUpOverDueDealWithService>(() => new PickUpOverDueDealWithService());
        public static PickUpOverDueDealWithService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private EFContext context;

        PickUpTaskRepository pickUpTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<PickUpTaskRepository>();

        OrderDetailPickUpRepository orderDetailPickUpRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderDetailPickUpRepository>();
        ShopShowConfigRepository shopShowConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShopShowConfigRepository>();
        ConsumeTaskRepository consumeTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 分账交易解冻任务表
        /// </summary>
        TradeRebateThawTaskRepository trThawTaskRepo
        {
            get { return RepositoryContainer.Resolve<TradeRebateThawTaskRepository>(); }
        }

        /// <summary>
        /// 分销交易单
        /// </summary>
        DistributionTradeRepository disTradeRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionTradeRepository>();

        /// <summary>
        /// 分销订单
        /// </summary>
        DistributionOrderRepository disOrderRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 分销交易解冻任务 仓储
        /// </summary>
        DistributionReleaseTaskRepository disReleaseTaskRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

        DeliveryLogRepository deliveryLogRep => MongoDB.Repository.RepositoryContainer.Resolve<DeliveryLogRepository>();

        public PickUpOverDueDealWithService()
        {
            this.context = new EFContext();
        }
        #endregion

        public void Job()
        {
            //每次找一条数据的原因是防止不能判断出是否是最后一个(如果是最后一个退的话,需要更新整笔订单的状态)
            var info = pickUpTaskRep.Get(o => o.Timce < 20 && o.Status == 1 && (!o.VerifyTime.HasValue || o.VerifyTime.Value <= DateTime.Now.ToUniversalTime()));
            if (info == null)
            {
                return;
            }

            try
            {
                #region 判断自提明细状态是否改变
                var pickUp = orderDetailPickUpRep.Get(o => o.OrderDetailID == info.OrderDetailID);
                if (pickUp.PickUpStatus == Enum.PickUpStatusEnum.Used || pickUp.PickUpStatus == Enum.PickUpStatusEnum.ExpirePartRefound || pickUp.PickUpStatus == Enum.PickUpStatusEnum.NoUse || pickUp.Quantity <= 0)
                {//当前已经核销后不做处理
                    info.Status = 0;
                    pickUpTaskRep.UpdateOne(o => o.ID == info.ID, x => x.Set(t => t.Status, 0));
                    return;
                }
                #endregion
                switch (info.Type)
                {
                    case Enum.PickUpOverDueType.Refund:
                        AutoRefund(info, pickUp);
                        break;
                    case Enum.PickUpOverDueType.Complete:
                        AutoComplete(info, pickUp);
                        break;
                    default:
                        break;
                }
                TaskSuccess(info);
            }
            catch (Exception e)
            {
                TaskFail(info);
                Loger.GetInstance.LogError("PickUpOverDueDealWithService error:" + e.Message, e);
            }

        }
        /// <summary>
        /// 自动退款
        /// </summary>
        /// <param name="info"></param>
        /// <param name="pickUp"></param>
        private void AutoRefund(PickUpTask info, OrderDetailPickUp pickUp)
        {
            var request = new AutoRefundRequest()
            {
                MallID = info.MallID,
                ShopID = info.ShopID,
                UID = info.UID,
                UName = "自提逾期,系统自动退款",
                OrderID = info.OrderID,
                OrderDetailID = info.OrderDetailID,
                BackQuantity = (int)info.Quantity,
                ReturnNote = "",
                ReturnReason = "提货有效期已过，系统自动退款",
                IsForce = true,
                Timestamp = DateTime.UtcNow.ToString(),
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

            //添加日志
            var log = new DeliveryLog
            {
                DeliveryCouponID = pickUp.DeliveryCouponID,
                MallID = pickUp.MallID,
                ShopID = pickUp.ShopID,
                OrderDetailID = pickUp.OrderDetailID,
                OrderID = pickUp.OrderID,
                OperationTime = DateTime.Now,
                OperatorID = 0,
                OperatorName = "系统操作",
                Quantity = pickUp.Quantity - pickUp.PickUpQuantity,
                OperationType = Enum.DeliveryOperationType.AutoRefunding
            };
            log.GetRemark();
            deliveryLogRep.Insert(log);

            var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
            if (result.Code != (int)CodeEnum.Success)
            {
                throw new Exception("自动退款错误：" + result.Message);
            }


        }
        /// <summary>
        /// 自动完成交易
        /// </summary>
        /// <param name="info"></param>
        /// <param name="pickUp"></param>
        private void AutoComplete(PickUpTask info, OrderDetailPickUp pickUp)
        {
            #region 
            var orderPickUps = orderDetailPickUpRep.GetList(o => o.OrderID == info.OrderID);
            if (orderPickUps.Where(o => o.PickUpStatus != Enum.PickUpStatusEnum.Used && o.PickUpStatus != Enum.PickUpStatusEnum.NoUse && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireComplete && o.PickUpStatus != Enum.PickUpStatusEnum.ExpirePartComplete && o.PickUpStatus != Enum.PickUpStatusEnum.ExpireRefound && o.PickUpStatus != Enum.PickUpStatusEnum.ExpirePartRefound && o.ID != pickUp.ID).Count() == 0)//是最后一笔
            {
                OrderComplete(pickUp);
            }
            #endregion

            #region 修改自提订单名字的状态
            pickUp.PickUpStatus = pickUp.PickUpQuantity > 0 ? PickUpStatusEnum.ExpirePartComplete : Enum.PickUpStatusEnum.ExpireComplete;
            orderDetailPickUpRep.UpdateOne(o => o.ID == pickUp.ID, pickUp);
            //pickUpTaskRep.DeleteOne(o => o.ID == info.ID);
            #endregion

            //添加日志
            var log = new DeliveryLog
            {
                DeliveryCouponID = pickUp.DeliveryCouponID,
                MallID = pickUp.MallID,
                ShopID = pickUp.ShopID,
                OrderDetailID = pickUp.OrderDetailID,
                OrderID = pickUp.OrderID,
                OperationTime = DateTime.Now,
                OperatorID = 0,
                OperatorName = "系统操作",
                Quantity = pickUp.Quantity - pickUp.PickUpQuantity,
                OperationType = Enum.DeliveryOperationType.AutoComplete
            };
            log.GetRemark();
            deliveryLogRep.Insert(log);
        }

        private void OrderComplete(OrderDetailPickUp pickUp)
        {
            var order = context.Orders.FirstOrDefault(o => o.ID == pickUp.OrderID);
            if (order.OrderStatus != OrderStatus.Accomplished)
            {
                order.OrderStatus = OrderStatus.Accomplished;
                order.LogisticsStatus = LogisticsStatus.Received;
                order.ReceiptTime = DateTime.Now;
                order.UpdateTime = DateTime.Now;
                order.Updator = "System";
                order.UpdatorID = 0;
                context.Update(order);
                context.SaveChanges();
            }
            OrderComplete(order);
            if (!CustomHelper.IsCustomOrder(order.OrderType))
            {
                ///添加开票任务
                InvoiceService.GetInstance.AddInvoiceTask(order.MallID, order.ShopID, order.ID, order.OrderTradeID);
            }
        }


        public void OrderComplete(Order order)
        {


            #region 分赃资金解冻
            CreateTradeRebateThawTask(order);
            #endregion

            #region 添加消费积分

            if (order.PayType != Mallcoo.Lib.Enum.PayType.NoSelect && order.TotalPrice2 > 0)
            {
                //如何该商户开启了消费积分，则新增一条消费积分的任务表，并标识该订单为已经消费积分过(任务中标识)
                var shopConfig = shopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                if (shopConfig != null && shopConfig.IsConsume)
                {
                    //创建一条消费积分任务
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = order.ID
                    };

                    consumeTaskRep.Insert(consumeTask);
                }
            }

            #endregion

            #region 分佣佣金解冻
            AddDisReleaseTasks(order.ID, DateTime.Now);
            #endregion
        }

        /// <summary>
        /// 订单自动完成时如果是最后一笔 需要解冻资金
        /// </summary>
        /// <param name="order"></param>
        private void CreateTradeRebateThawTask(Order order)
        {
            if (string.IsNullOrEmpty(order.TradeRebateNo) == false)
            {
                #region 分账交易单解冻


                //找到该商户维度下 没有确认收货且没有全额退款的 订单
                var unDisposeOrders = context.Orders.FirstOrDefault(x => x.TradeRebateNo == order.TradeRebateNo
                && (x.ReceiptTime.HasValue == false && x.LogisticsStatus != LogisticsStatus.Received && x.IsAllRefund == false));

                //如果不存在未确认收货且没有全额退款的订单，则表示所有订单都已经处理，需要解冻
                if (unDisposeOrders == null)
                {
                    #region 创建一条解冻任务
                    TradeRebateThawTask thawTask = new TradeRebateThawTask()
                    {
                        TradeRebateNo = order.TradeRebateNo,
                        OrderTradeID = order.OrderTradeID,
                    };
                    trThawTaskRepo.Insert(thawTask);
                    #endregion
                }

                #endregion
            }
        }

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="receiptTime"></param>
        public void AddDisReleaseTasks(long orderID, DateTime receiptTime)
        {
            //获取该订单下，待发放的分销订单
            var dOrder = disOrderRepo.Get(x => x.OrderID == orderID);
            if (dOrder == null)
            {
                return;//不存在，则说明无须解冻
            }

            var dTradeList = disTradeRepo.GetList(x => x.DOrderNo == dOrder.DOrderNo && x.DTradeStatus == Enum.DTradeStatus.UnRelease);
            if (dTradeList.Count == 0)
            {
                return;//不存在，则说明无须解冻
            }

            foreach (var dTrade in dTradeList)
            {
                disReleaseTaskRepo.AddTask(dTrade.ID, receiptTime);
            }
        }

        /// <summary>
        /// 任务失败
        /// </summary>
        /// <param name="info"></param>
        private void TaskFail(PickUpTask info)
        {
            info.Timce += 1;
            info.VerifyTime = DateTime.Now.AddHours(5);
            pickUpTaskRep.UpdateOne(o => o.ID == info.ID, x => x.Set(t => t.Timce, info.Timce).Set(t => t.VerifyTime, info.VerifyTime));
        }
        /// <summary>
        /// 任务成功
        /// </summary>
        /// <param name="info"></param>
        private void TaskSuccess(PickUpTask info)
        {
            info.Status = -1;
            pickUpTaskRep.UpdateOne(o => o.ID == info.ID, x => x.Set(t => t.Status, -1));
        }

    }
}
