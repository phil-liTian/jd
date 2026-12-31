using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class RefundBusiness
    {
        #region GetInstance

        private static Lazy<RefundBusiness> _instance = new Lazy<RefundBusiness>(() => new RefundBusiness());
        public static RefundBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region init repo
        /// <summary>
        /// 交易分账退还仓储
        /// </summary>
        TradeRebateReturnRepository tradeRebateReturnRep => RepositoryContainer.Resolve<TradeRebateReturnRepository>();

        /// <summary>
        ///  商场配置信息 仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        ///积分退还任务 仓储
        /// </summary>
        BonusReturnTaskRepository bonusReturnTaskRep => RepositoryContainer.Resolve<BonusReturnTaskRepository>();

        /// <summary>
        /// 退款单数据推入MQ任务 仓储
        /// </summary>
        PostReturnSaleToMQTaskRepository postReturnSaleToMQTaskRep => RepositoryContainer.Resolve<PostReturnSaleToMQTaskRepository>();

        /// <summary>
        /// 库存退还 仓储
        /// </summary>
        InventoryReturnNewRepository inventoryReturnNewRep => RepositoryContainer.Resolve<InventoryReturnNewRepository>();
        
        /// <summary>
        /// 订单自提信息 仓储
        /// </summary>
        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        /// <summary>
        /// 消费积分任务 仓储
        /// </summary>
        ConsumeTaskRepository consumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 提货券 仓储
        /// </summary>
        DeliveryCouponRepository deliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();

        /// <summary>
        /// 商户显示信息 仓储
        /// </summary>
        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();
        #endregion

        /// <summary>
        /// 退款完成回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <param name="updateName"></param>
        /// <param name="IsCheckLock"></param>//是否检查redis锁，支付中心过来必须检查
        /// <returns></returns>
        public ResponseModel<CodeEnum> RefundCallBack(RefundNotifyRequest refundNotify, string updateName = "支付中心", bool IsCheckLock = false)
        {
            ResponseModel<CodeEnum> result = new ResponseModel<CodeEnum>();
            if (refundNotify == null)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "Mc.PayCenter.Protocol.AppRefundNotify is null";
                return result;
            }
            
            long updateID = 0;
            try
            {
                using (var context = new EFContext())
                {
                    var orderReturn = context.ReturnOrders.Where(r => r.RefundNo == refundNotify.RefundNo).FirstOrDefault();

                    //如果未找到orderReturn，可能是因为合单时：京东速配运费+积分退款方式,此时需要通过tradeRebateReturn中找到对应的OrderReturn
                    if (orderReturn == null)
                    {
                        var tradeRebateReturn = tradeRebateReturnRep.Get(x => x.RefundNo == refundNotify.RefundNo);
                        if (tradeRebateReturn != null)
                        {
                            orderReturn = context.ReturnOrders.Where(r => r.RefundNo == tradeRebateReturn.RefRefundNo).FirstOrDefault();
                        }
                    }

                    #region 基础数据校验
                    if (orderReturn == null || orderReturn.ReturnOrderStatus != ReturnOrderStatus.WaitReturn)
                    {
                        throw new Exception("抱歉，未找到该退款单，或该退款单当前不处于“退款中”，无法进行退款");
                    }
                    var order = context.Orders.FirstOrDefault(r => r.ID == orderReturn.OrderID);
                    if (order == null)
                    {
                        throw new Exception("退款订单不存在");
                    }

                    var orderDetailList = context.OrderDetails.Where(r => r.ID == orderReturn.OrderDetailID).ToList();
                    var returnOrderDetailList = context.OrderDetails.Where(r => r.ID == orderReturn.ReturnOrderDetailID).ToList();

                    if (returnOrderDetailList.Count == 0)
                    {
                        throw new Exception("没有退款已审核的商品");
                    }

                    if (order.ProductSource3TP == ProductSource3TP.JD)
                    {
                        if (!(orderReturn.ThirdPartyReturnOrderStatus == ShoppingMall.Enum.ThirdPartyReturnOrderStatus.Returned || orderReturn.ThirdPartyReturnOrderStatus == ShoppingMall.Enum.ThirdPartyReturnOrderStatus.None))
                        {
                            throw new Exception("京东未成功退款");
                        }
                    }

                    #endregion

                    #region Redis锁

                    bool locked = rep_Redis.LockeTake(order.ID + "", "ReturnOrder");
                    if (!locked && IsCheckLock)
                    {
                        result.Code = CodeEnum.Error.GetValue();
                        result.Message = "订单正在处理，请稍后";
                        return result;
                    }
                    #endregion

                    var isLastRefund = IsAllRefunded(context, orderReturn, order, returnOrderDetailList, true); //判断是否为最后一笔退款

                    #region 实体的退款状态变更
                    if (refundNotify.Success)   //退款成功
                    {
                        orderReturn.ReturnOrderStatus = ReturnOrderStatus.Returned;

                    }
                    else   //退款失败
                    {
                        #region 目前支付中心退款失败时，永远不会通知，所以注释掉下面的代码

                        //orderReturn.ReturnOrderStatus = ReturnOrderStatus.ReturnFail;
                        //orderReturn.ReturnFailReason = refundNotify.ErrMsg;


                        //每次确认退款时，需要判断判断是否已经全部退款，如果全部退款的情况下，退运费
                        //普通订单未发货时(即没有expressNumber)，如果该订单下所有商品都已退货，则退还运费
                        //京东速配订单未发货后：1.如果是被用户拒收了而导致的未发货成功，则不退还运费
                        //order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus;
                        //order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                        //order.TotalPrice3 = order.TotalPrice2 + order.PostFee;

                        ////每次确认退款时，需要判断判断是否已经全部退款，如果全部退款的情况下，退运费
                        ////普通订单未发货时(即没有expressNumber)，如果该订单下所有商品都已退货，则退还运费
                        ////京东速配订单未发货后：1.如果是被用户拒收了而导致的未发货成功，则不退还运费
                        //if (isLastRefund && order.DeliverType == DeliverType.Logistics && order.PostFee > 0)
                        //{
                        //    if ((order.TransportFormType == TransportFormType.JDSend && order.JDSendStatus != JDSendStatus.Refused && order.JDSendStatus != JDSendStatus.Completed)
                        //        || (order.TransportFormType != TransportFormType.JDSend && string.IsNullOrEmpty(order.ExpressNumber)))
                        //    {
                        //        order.BackTotalPrice -= order.PostFee;
                        //    }
                        //}

                        #endregion
                    }
                    orderReturn.ReturnedTime = DateTime.Now;
                    orderReturn.TransactionId = refundNotify.TransactionId;
                    orderReturn.UpdatorID = updateID;
                    orderReturn.Updator = updateName;
                    context.Update<ReturnOrder>(orderReturn);
                    
                    var orderHistory = OrderBusiness.GetInstance.AddOld(orderReturn.OrderID, updateID, updateName);

                    if (!order.IsRefund)
                        order.IsRefund = IsRefund(context, order);//判断是否退款过
                    order.IsRefunding = IsRefunding(context, order, refundNotify);//判断是否正在退款
                    order.IsAllRefund = refundNotify.Success && isLastRefund; //判断是否为最后一笔退款
                    //JD商品，判断是否退款
                    if (refundNotify.Success && isLastRefund && order.ProductSource3TP == ProductSource3TP.JD)
                    {
                        order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Refunded;
                    }
                    order.UpdatorID = updateID;
                    order.Updator = updateName;
                    order.UpdateTime = DateTime.Now;
                    context.Update<Order>(order);

                    foreach (var returnOrderDetail in returnOrderDetailList)
                    {
                        var _orderDetail = context.OrderDetails.Where(x => x.ID == returnOrderDetail.SourceOrderDetailID).FirstOrDefault();

                        _orderDetail.IsRefunding = false;
                        if (_orderDetail.BackQuantity == _orderDetail.Quantity)
                        {
                            _orderDetail.IsAllRefund = true;
                        }
                        if (_orderDetail.BackQuantity > 0)
                        {
                            _orderDetail.IsRefund = true;
                        }

                        if (refundNotify.Success)
                        {
                            returnOrderDetail.OrderDetailStatus = OrderDetailStatus.Refunded;
                        }
                        else
                        {
                            _orderDetail.BackQuantity -= returnOrderDetail.BackQuantity;
                            _orderDetail.BackPrice -= Convert.ToDouble(returnOrderDetail.BackPrice);
                            _orderDetail.BackPoints -= Convert.ToDouble(returnOrderDetail.BackPoints);
                            _orderDetail.SubTotalPrice2 = Convert.ToDouble(_orderDetail.SubTotalPrice - Convert.ToDecimal(_orderDetail.BackPrice));
                            _orderDetail.SubTotalPoints2 = Convert.ToDouble(_orderDetail.SubTotalPoints - Convert.ToDecimal(_orderDetail.BackPoints));

                            returnOrderDetail.Status = Mc.Mall.Enum.Status.Deleted;
                            returnOrderDetail.OrderDetailStatus = OrderDetailStatus.SystemClose;
                        }
                        returnOrderDetail.Updator = updateName;
                        returnOrderDetail.UpdatorID = updateID;
                        returnOrderDetail.UpdateTime = DateTime.Now;
                        context.Update<OrderDetail>(returnOrderDetail);
                        context.Update<OrderDetail>(_orderDetail);
                    }

                    context.SaveChanges();
                    OrderBusiness.GetInstance.AddNew(orderHistory);
                    OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, order.UID, order.UserName, "支付中心退款", OrderOperateType.Refund_Pay);

                    #endregion

                    //如果退款失败，则无需执行后面的流程
                    if (!refundNotify.Success)
                    {
                        return result;
                    }

                    #region 退还积分
                    ReturnBonus(order, orderReturn);
                    #endregion

                    #region 添加 归还库存任务
                    ReturnInventory(order, returnOrderDetailList);
                    #endregion

                    #region 退款成功后，消息通知给用户
                    ReturnMessage(order);
                    #endregion

                    #region 退款成功后，将退款单数据推入MQ，并需要退还已经发放的奖励
                    if (refundNotify.Success)
                    {
                        postReturnSaleToMQTaskRep.Insert(new PostReturnSaleToMQTask()
                        {
                            ReturnOrderID = orderReturn.ID
                        });
                    }
                    #endregion

                    #region 交易分账解冻
                    TradeRebateBusiness.GetInstance.CreateTradeRebateThawTask(order);
                    #endregion

                    #region 自提订单 修改自提明细状态 仅自动退款时
                    if (order.DeliverType == DeliverType.StorePickup)
                    {
                        UpdateOrderPickUpStatus(order, orderReturn.OrderDetailID);
                    }
                    #endregion

                    rep_Redis.LockRelease(refundNotify.RefundId + "", "ReturnOrder");
                }
            }
            catch (Exception ex)
            {
                rep_Redis.LockRelease(refundNotify.RefundId + "", "ReturnOrder");
                result.Code = CodeEnum.Error.GetValue();
                result.Message = ex.ToString();
            }
            return result;
        }

        #region 当前订单退款状态判断 1. 退款中， 2. 全额退款 3. 曾经退款过
        
        /// <returns></returns>
        /// 是否已全额退款
        /// </summary>
        /// <param name="context"></param>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool IsAllRefunded(EFContext context, ReturnOrder orderReturn, Order order, List<OrderDetail> returnOrderDetailList, bool isNotify = false)
        {
            var isLastReturnOrder = false;
            //获取所有已经退款成功的退款单
            var orderAllDetails = context.OrderDetails.Where(r => r.OrderID == order.ID && r.OrderMode == OrderMode.Order &&
                                                                     r.Status == Mc.Mall.Enum.Status.Normal);

            var returnOrderDetails = context.OrderDetails.Where(r => r.OrderID == order.ID && r.OrderMode == OrderMode.ReplenishOrder &&
                                                              (r.OrderDetailStatus == OrderDetailStatus.Refunded || (!isNotify && r.OrderDetailStatus == OrderDetailStatus.RefundAudited)) &&
                                                              r.Status == Mc.Mall.Enum.Status.Normal);
            var returnCount = returnOrderDetails.ToList().Sum(o => o.BackQuantity) + returnOrderDetailList.ToList().Sum(o => o.BackQuantity);
            //根据数量判断是否时最后一笔
            if (returnCount == orderAllDetails.Sum(o => o.Quantity))
            {
                isLastReturnOrder = true;
            }

            return isLastReturnOrder;
        }
        /// <summary>
        /// 是否存在正在退款的订单
        /// </summary>
        /// <param name="context"></param>
        /// <param name="order"></param>
        /// <param name="refundNotify"></param>
        /// <returns></returns>
        private bool IsRefunding(EFContext context, Order order, RefundNotifyRequest refundNotify)
        {
            var isRefunding = false;

            ///获取除此以外正在退款的退款单
            var allProcessingReturnOrder = context.ReturnOrders.Where(x => x.OrderID == order.ID && x.RefundNo != refundNotify.RefundNo &&
                                    (x.ReturnOrderStatus == ReturnOrderStatus.Approved
                                    || x.ReturnOrderStatus == ReturnOrderStatus.Delivering
                                    || x.ReturnOrderStatus == ReturnOrderStatus.Request)).ToList();

            if (allProcessingReturnOrder.Count > 0)
            {
                isRefunding = true;
            }
            else
            {
                isRefunding = false;
            }

            return isRefunding;
        }

        /// <summary>
        /// 是否退款过
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool IsRefund(EFContext context, Order order)
        {
            var isRefund = false;
            var returnOrders = context.ReturnOrders.Where(o => o.OrderID == order.ID && (o.ReturnOrderStatus != ReturnOrderStatus.ReturnFail || o.ReturnOrderStatus != ReturnOrderStatus.Canceled || o.ReturnOrderStatus != ReturnOrderStatus.Reject));
            if (returnOrders.Count() > 0)
            {
                isRefund = true;
            }
            else
            {
                isRefund = false;
            }
            return isRefund;
        }

        #endregion

        /// <summary>
        /// 退款后的消息通知
        /// </summary>
        /// <param name="order"></param>
        private void ReturnMessage(Order order)
        {
            try
            {
                var config = mallConfigRep.Get(r => r.MallID == order.MallID);
                if (config != null && config.IsNoticeCustomer.HasValue && config.IsNoticeCustomer.Value == true)
                {
                    var phone = order.ReceiverPhone;
                    var receiver = order.Receiver;
                    if (string.IsNullOrWhiteSpace(phone))
                    {
                        //var orderUser = new UserRepository().GetByIDs(new List<long>() { order.UID }).FirstOrDefault();
                        var orderUser = CommonHelper.GetUserByID(order.MallID, order.UID);
                        if (orderUser != null)
                        {
                            phone = orderUser.Mobile;
                            if (string.IsNullOrWhiteSpace(receiver))
                            {
                                receiver = orderUser.GetName();
                            }
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(phone))
                    {
                        var template = string.Format(config.NoticeCustomerSmsTemplate, receiver, order.OrderNo);
                        var ret =SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
                        {
                            MallID = order.MallID,
                            Mobile = phone,
                            Message = template,
                            SmsSendType = SmsHelper.SmsSendType.Content
                        });
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// 将 退还库存 添加到任务表中
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        private void ReturnInventory(Order order, List<OrderDetail> orderDetails)
        {
            var returnInventory = new InventoryReturnNew();
            returnInventory.MallID = order.MallID;
            returnInventory.ShopID = order.ShopID;
            returnInventory.OrderNo = order.OrderNo;
            returnInventory.ThirdType = orderDetails[0].InventoryThirdType;
            returnInventory.VipCode = orderDetails[0].VipCode;
            foreach (var orderDetail in orderDetails)
            {
                var returnItem = new ReturnItem()
                {
                    ProductID = orderDetail.ProductID,
                    PropertyValueIds = orderDetail.PropertyValueIds,
                    ItemSkuCode = orderDetail.ProductSpecCode,
                    Price = orderDetail.Price,
                    Quantity = orderDetail.BackQuantity,
                    OrderTime = orderDetail.CreateTime,
                };
                returnInventory.ReturnItemList.Add(returnItem);
            }
            inventoryReturnNewRep.Insert(returnInventory);
        }

        /// <summary>
        /// 退还积分（后台任务异步退还）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        private void ReturnBonus(Order order, ReturnOrder orderReturn)
        {
            if (!order.MemberPay)
            {
                //下单时没有用积分支付过，则此处无需退还积分
                return;
            }

            #region 将退还积分任务添加到定时任务中
            BonusReturnTask brTask = new BonusReturnTask()
            {
                Bonus = (double)orderReturn.ReturnBonus,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = orderReturn.RefundNo,
                OrderTradeNo=order.OrderTradeNo,
                MallID = order.MallID,
                UserID = order.UID,
                Reason = "用户申请退款退还抵扣积分"
            };
            bonusReturnTaskRep.Insert(brTask);
            #endregion

            #region 将退还积分保存在订单交易流水中
            OrderTradeDetail tradeDetail = new OrderTradeDetail()
            {
                MallID = orderReturn.MallID,
                MemberPay = true,
                TradePipelineType = TradePipelineType.AutoRefund,
                OrderTradeID = order.OrderTradeID,
                OrderTradeNo = order.OrderTradeNo,
                UpdateTime = DateTime.Now,
                PayType = PayType.NoSelect,
                TotalPoints = orderReturn.ReturnBonus,
                Desc = brTask.Reason
            };
            using (var context = new EFContext())
            {
                context.OrderTradeDetails.Add(tradeDetail);
            }
            #endregion
        }
        
        /// <summary>
        /// 自提订单 退款时需要修改自提订单的状态 
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        private void UpdateOrderPickUpStatus(Order order, long orderDetailId)
        {
            var orderDetailPickUps = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID);
            var orderDetailPickUp = orderDetailPickUps.FirstOrDefault(o => o.OrderID == order.ID && o.OrderDetailID == orderDetailId);
            if (orderDetailPickUp == null || orderDetailPickUp.PickUpStatus != PickUpStatusEnum.ExpireRefounding)
            {
                return;
            }
            //判断是否是最后一笔 修改订单明细的状态
            if (orderDetailPickUps.Where(o => o.PickUpStatus != PickUpStatusEnum.Used && o.PickUpStatus != PickUpStatusEnum.ExpireComplete && o.PickUpStatus != PickUpStatusEnum.ExpireRefound && o.ID != orderDetailPickUp.ID).Count() == 0)
            {
                orderDetailPickUp.PickUpStatus = PickUpStatusEnum.ExpireRefound;
                orderDetailPickUpRep.UpdateOne(o => o.ID == orderDetailPickUp.ID, orderDetailPickUp);

                if (order.OrderStatus != OrderStatus.Accomplished && order.PayType != Mc.Mall.Enum.PayType.NoSelect && order.TotalPrice2 > 0)
                {
                    var coupon = deliveryCouponRep.Get(o => o.OrderID == order.ID);
                    deliveryCouponRep.UpdateOne(r => r.ID == coupon.ID, r => r.Set(t => t.UsedTime, DateTime.Now)
                                                                              .Set(t => t.OperatorID, 0)
                                                                              .Set(t => t.OperatorName, "系统自动完成")
                                                                              .Set(t => t.UseStatus, DeliveryCouponUseStatus.Used));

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
            }
        }

    }
}
