using Mc.Mall.Enum;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.General.Invoice;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Web.Util.Custom;
using ShoppingMallService.Business.MallShop;
using ShoppingMallService.Business.Model;
using ClientUserContractModel = Mc.ClientUser.Service.ContractModel;

namespace ShoppingMallService.Business
{
    public partial class ReturnOrderBusiness
    {
        #region 自动取消退款单

        /// <summary>
        /// 自动取消退款单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="mallId"></param>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
        /// <param name="orderDetail"></param>
        /// <param name="returnOrderDetail"></param>
        /// <returns></returns>
        private ResponseModel AutoCancelReturnOrder(long uid, string uName, Order order, ReturnOrder returnOrder, OrderDetail orderDetail, OrderDetail returnOrderDetail)
        {
            ResponseModel result = new ResponseModel();

            #region 基础数据校验

            if (order == null || order.ID == 0 || orderDetail == null || orderDetail.ID == 0 || returnOrderDetail == null || returnOrderDetail.ID == 0 || returnOrder == null || returnOrder.ID == 0)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "数据异常，请刷新页面或联系系统管理员";
                return result;
            }

            #endregion

            #region 取消猫酷退款单

            using (UnitOfWork work = new UnitOfWork())
            {
                //更新退单
                returnOrder.ReturnOrderStatus = ReturnOrderStatus.Canceled;
                returnOrder.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Canceled;
                returnOrder.UserCancelTime = DateTime.Now;
                returnOrder.UpdatorID = uid;
                returnOrder.UpdateTime = DateTime.Now;
                returnOrder.Updator = uName;

                //更新订单明细
                orderDetail.IsAllRefund = false;
                orderDetail.IsRefunding = false;
                orderDetail.BackQuantity -= returnOrderDetail.BackQuantity;
                orderDetail.BackPrice -= Convert.ToDouble(returnOrderDetail.BackPrice);
                orderDetail.BackPoints -= Convert.ToDouble(returnOrderDetail.BackPoints);
                orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                orderDetail.UpdatorID = uid;
                orderDetail.UpdateTime = DateTime.Now;
                orderDetail.Updator = uName;
                #region 判断是否曾经退款成功过
                //取消退款申请后，如果backQuantity还是大于0，说明之前有成功退款过,否则表示没有退款过
                if (orderDetail.BackQuantity > 0)
                {
                    orderDetail.IsRefund = true;
                }
                else
                {
                    orderDetail.IsRefund = false;
                }

                #endregion

                //更新退款单明细
                returnOrderDetail.Status = Status.Deleted;
                returnOrderDetail.OrderDetailStatus = OrderDetailStatus.SystemClose;
                returnOrderDetail.UpdatorID = uid;
                returnOrderDetail.UpdateTime = DateTime.Now;
                returnOrderDetail.Updator = uName;

                var orderHistory = OrderBusiness.GetInstance.AddOld(returnOrder.OrderID, uid, uName);
                order.UpdatorID = uid;
                order.Updator = uName;
                order.UpdateTime = DateTime.Now;
                order.BackTotalPoints -= Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.BackTotalPrice -= Convert.ToDecimal(returnOrderDetail.BackPrice);
                order.TotalPoints2 = order.TotalPoints2 + Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
                order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus;
                order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                order.TotalPrice3 = order.TotalPrice2 + order.PostFee;

                #region 判断是否订单是否还有其它正在退款的退款单

                var allProcessingReturnOrder = work.ReturnOrderRep.GetList(x => x.OrderID == order.ID && x.ID != returnOrder.ID &&
                                        (x.ReturnOrderStatus == ReturnOrderStatus.Approved
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Delivering
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Request
                                        || x.ReturnOrderStatus == ReturnOrderStatus.WaitReturn));

                if (allProcessingReturnOrder.Count() > 0)
                {
                    order.IsRefunding = true;
                }
                else
                {
                    order.IsRefunding = false;
                }

                #endregion

                work.context.Update<ReturnOrder>(returnOrder);
                work.context.Update<OrderDetail>(orderDetail);
                work.context.Update<OrderDetail>(returnOrderDetail);
                work.context.Update<Order>(order);
                work.context.SaveChanges();
                OrderBusiness.GetInstance.AddNew(orderHistory);
                //更新订单优惠明细
                CancelOrderPromotionDetail(orderDetail, returnOrderDetail, returnOrder);

                OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, uName, "系统关闭退款单", OrderOperateType.Refund_Cancel);
            }

            #endregion

            return result;
        }

        #endregion

        #region 当前订单退款状态判断 1. 退款中， 2. 全额退款 3. 曾经退款过

        /// <returns></returns>
        /// 是否已全额退款
        /// </summary>
        /// <param name="context"></param>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool IsAllRefunded(EFContext context, long orderID, OrderDetail returnOrderDetail, bool isNotify = false)
        {
            var isLastReturnOrder = false;
            //获取所有已经退款成功的退款单
            var orderAllDetails = context.OrderDetails.Where(r => r.OrderID == orderID && r.OrderMode == OrderMode.Order &&
                                                                     r.Status == Mc.Mall.Enum.Status.Normal);

            var returnOrderDetails = context.OrderDetails.Where(r => r.OrderID == orderID && r.OrderMode == OrderMode.ReplenishOrder &&
                                                              (r.OrderDetailStatus == OrderDetailStatus.Refunded || (!isNotify && r.OrderDetailStatus == OrderDetailStatus.RefundAudited)) &&
                                                              r.Status == Mc.Mall.Enum.Status.Normal);
            var returnCount = returnOrderDetails.ToList().Sum(o => o.BackQuantity) + returnOrderDetail.BackQuantity;
            //根据数量判断是否时最后一笔
            if (returnCount == orderAllDetails.Sum(o => o.Quantity))
            {
                isLastReturnOrder = true;
            }

            return isLastReturnOrder;
        }

        private bool IsAllRefunded(OrderUnitOfWork work, long orderID, OrderDetail returnOrderDetail, bool isNotify = false)
        {
            var isLastReturnOrder = false;
            //获取所有已经退款成功的退款单
            var orderAllDetails = work.OrderDetailRep.GetList(r => r.OrderID == orderID && r.OrderMode == OrderMode.Order &&
                                                                     r.Status == Mc.Mall.Enum.Status.Normal);

            var returnOrderDetails = work.OrderDetailRep.GetList(r => r.OrderID == orderID && r.OrderMode == OrderMode.ReplenishOrder &&
                                                              (r.OrderDetailStatus == OrderDetailStatus.Refunded || (!isNotify && r.OrderDetailStatus == OrderDetailStatus.RefundAudited)) &&
                                                              r.Status == Mc.Mall.Enum.Status.Normal);
            var returnCount = returnOrderDetails.ToList().Sum(o => o.BackQuantity) + returnOrderDetail.BackQuantity;
            //根据数量判断是否时最后一笔
            if (returnCount == orderAllDetails.Sum(o => o.Quantity))
            {
                isLastReturnOrder = true;
            }

            return isLastReturnOrder;
        }

        /// <summary>
        /// 是否开始退运费
        /// </summary>
        /// <param name="context"></param>
        /// <param name="order"></param>
        /// <param name="returnOrderDetail"></param>
        /// <param name="isNotify"></param>
        /// <returns></returns>
        private bool IsReturnPostFee(UnitOfWork context, Order order, OrderDetail returnOrderDetail, bool isNotify = false)
        {
            var isReturnPostFee = false;
            //获取所有已经退款成功的退款单
            var orderAllDetails = context.OrderDetailRep.GetList(r => r.OrderID == order.ID && r.OrderMode == OrderMode.Order &&
                                                                     r.Status == Mc.Mall.Enum.Status.Normal);

            var returnOrderDetails = context.OrderDetailRep.GetList(r => r.OrderID == order.ID && r.OrderMode == OrderMode.ReplenishOrder && r.ID != returnOrderDetail.ID &&
                                                              (r.OrderDetailStatus == OrderDetailStatus.Refunded || (!isNotify && r.OrderDetailStatus == OrderDetailStatus.RefundAudited)) &&
                                                              r.Status == Mc.Mall.Enum.Status.Normal);

            var returnCount = returnOrderDetails.ToList().Sum(o => o.BackQuantity) + returnOrderDetail.BackQuantity;

            //判断是否退运费逻辑
            if (returnCount == orderAllDetails.Sum(o => o.Quantity))
            {
                if (order.DeliverType == DeliverType.Logistics && order.PostFee > 0)
                {
                    if ((order.TransportFormType == TransportFormType.JDSend && order.JDSendStatus != JDSendStatus.Refused && order.JDSendStatus != JDSendStatus.Completed)
                        || (order.TransportFormType != TransportFormType.JDSend && string.IsNullOrEmpty(order.ExpressNumber)))
                    {
                        isReturnPostFee = true;
                    }
                }
            }

            return isReturnPostFee;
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
                        var ret = SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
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
        private void ReturnInventory(Order order, OrderDetail orderDetail)
        {
            var returnInventory = new InventoryReturnNew();
            returnInventory.MallID = order.MallID;
            returnInventory.ShopID = order.ShopID;
            returnInventory.OrderNo = order.OrderNo;
            returnInventory.ThirdType = orderDetail.InventoryThirdType;
            returnInventory.VipCode = orderDetail.VipCode;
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
            var isCustom = CustomHelper.IsCustomOrder(order.OrderType);
            BonusReturnTask brTask = new BonusReturnTask()
            {
                Bonus = (double)orderReturn.ReturnBonus,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = orderReturn.RefundNo,
                OrderTradeNo = order.OrderTradeNo,
                MallID = order.MallID,
                UserID = order.UID,
                Reason = isCustom ? "用户申请退款退还抵扣酒币" : "用户申请退款退还抵扣积分"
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
        private void UpdateOrderPickUpStatus(Order order, OrderDetail orderDetail, int backQuantity, List<OrderDetail> orderDetails)
        {

            var orderDetailPickUps = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (orderDetails.Count != orderDetailPickUps.Count)
            { //判断自提明细是否补全  
                orderDetailPickUps = AddorderDetailPickUp(orderDetails, orderDetailPickUps);
            }
            var orderDetailPickUp = orderDetailPickUps.FirstOrDefault(o => o.OrderID == order.ID && o.OrderDetailID == orderDetail.ID);
            if (orderDetailPickUp == null)
            {
                return;
            }
            else if (orderDetailPickUp.PickUpStatus == PickUpStatusEnum.Used)//核销过后退款 不做调整 
            {
                return;
            }

            //先退未核销部分
            int unPickUp = orderDetailPickUp.Quantity - orderDetailPickUp.PickUpQuantity;
            if (unPickUp < backQuantity)
            {
                orderDetailPickUp.PickUpQuantity -= (backQuantity - unPickUp);
            }
            //退款后需要更新 订单明细中商品数量
            orderDetailPickUp.Quantity -= backQuantity;
            if (orderDetailPickUp.PickUpStatus == PickUpStatusEnum.ExpireRefounding)//自动逾期的情况
            {
                if (orderDetailPickUp.PickUpQuantity > 0)
                {
                    orderDetailPickUp.PickUpStatus = PickUpStatusEnum.ExpirePartRefound;
                }
                else
                {
                    orderDetailPickUp.PickUpStatus = PickUpStatusEnum.ExpireRefound;
                }
            }
            else
            {
                if (orderDetailPickUp.PickUpQuantity < 0) orderDetailPickUp.PickUpQuantity = 0;

                if (orderDetail.Quantity == orderDetail.BackQuantity)//全退
                {
                    orderDetailPickUp.PickUpStatus = PickUpStatusEnum.NoUse;
                }
                //只退了一部分
                else if (orderDetailPickUp.Quantity == orderDetailPickUp.PickUpQuantity)//核销过 剩余劝退
                {

                    orderDetailPickUp.PickUpStatus = PickUpStatusEnum.Used;
                }
                else if (orderDetailPickUp.Quantity - orderDetailPickUp.PickUpQuantity > 0)//还有未核销的数量
                {
                    if (orderDetailPickUp.PickUpExpire <= DateTime.Now)
                    {
                        orderDetailPickUp.PickUpStatus = PickUpStatusEnum.ExpirePartComplete;
                    }
                    //未备货 退款
                    else if (orderDetailPickUp.PickUpQuantity == 0)
                    {
                        orderDetailPickUp.PickUpStatus = PickUpStatusEnum.UnUse;
                    }
                    else
                    {
                        orderDetailPickUp.PickUpStatus = PickUpStatusEnum.PartUsed;
                    }

                }
                else
                { //出错的情况 不可能会小于0 
                    orderDetailPickUp.PickUpStatus = PickUpStatusEnum.NoUse;
                }
            }
            //如单个订单明细已核销完，需更新PickUpCompleteDate时间
            if (orderDetailPickUp.Quantity == orderDetailPickUp.PickUpQuantity)
            {
                orderDetailPickUp.PickUpCompleteDate = DateTime.Now;
            }
            if (orderDetailPickUp.ID != 0)
            {
                orderDetailPickUpRep.UpdateOne(o => o.ID == orderDetailPickUp.ID, orderDetailPickUp);
            }
            else
            {
                var list = orderDetailPickUps.Where(o => o.ID == 0).ToList();
                orderDetailPickUpRep.InsertBatch(list);
            }

            //判断是否是最后一笔 修改订单明细的状态
            if (orderDetailPickUps.Where(o => o.PickUpStatus != PickUpStatusEnum.NoUse
            && o.PickUpStatus != PickUpStatusEnum.Used
            && o.PickUpStatus != PickUpStatusEnum.ExpireComplete
            && o.PickUpStatus != PickUpStatusEnum.ExpireRefound
            && o.PickUpStatus != PickUpStatusEnum.ExpirePartRefound
            && o.PickUpStatus != PickUpStatusEnum.ExpirePartComplete).Count() == 0)
            {
                if (order.OrderStatus != OrderStatus.Accomplished)
                {
                    var coupon = deliveryCouponRep.Get(o => o.OrderID == order.ID);

                    DeliveryCouponUseStatus? deliveryCouponUseStatus = null;
                    //只有全部退款的时候才会修改自提券的状态 为不可用；
                    if (order.IsAllRefund)
                    {
                        deliveryCouponUseStatus = DeliveryCouponUseStatus.NotUse;
                    }
                    //如果有核销过的 并且没有自动完成状态（自动完成的状态可以再次核销）和处理中的商品 表示改自提券已经使用过
                    else if (orderDetailPickUps.Where(o => o.PickUpStatus == PickUpStatusEnum.Used
                    || o.PickUpStatus == PickUpStatusEnum.ExpireComplete
                    || o.PickUpStatus == PickUpStatusEnum.ExpirePartComplete
                    || o.PickUpStatus == PickUpStatusEnum.ExpirePartRefound).Count() > 0
                        && orderDetailPickUps.Where(o =>
                        o.PickUpStatus == PickUpStatusEnum.ExpireCompleting
                        || o.PickUpStatus == PickUpStatusEnum.ExpireRefounding
                        || o.PickUpStatus == PickUpStatusEnum.PartUsed).Count() == 0)
                    {
                        deliveryCouponUseStatus = DeliveryCouponUseStatus.Used;
                        if (orderDetailPickUps.Where(o => o.PickUpStatus == PickUpStatusEnum.ExpireComplete
                        || o.PickUpStatus == PickUpStatusEnum.ExpirePartComplete ||
                        (o.PickUpStatus == PickUpStatusEnum.NoUse && o.Quantity != o.PickUpQuantity)).Count() > 0)
                        {
                            deliveryCouponUseStatus = null;
                        }
                        order.OrderStatus = OrderStatus.Accomplished;
                        order.LogisticsStatus = LogisticsStatus.Received;
                        order.ReceiptTime = DateTime.Now;
                        order.UpdateTime = DateTime.Now;
                        order.Updator = "系统自动完成";
                        order.UpdatorID = 0;
                        if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation)
                        {
                            ///添加开票任务
                            InvoiceService.GetInstance.AddInvoiceTask(order);
                        }
                    }
                    if (deliveryCouponUseStatus.HasValue)
                    {
                        deliveryCouponRep.UpdateOne(r => r.ID == coupon.ID, r => r.Set(t => t.UsedTime, DateTime.Now)
                                                                                     .Set(t => t.OperatorID, 0)
                                                                                     .Set(t => t.OperatorName, "系统自动处理")
                                                                                     .Set(t => t.UseStatus, deliveryCouponUseStatus.Value));
                    }

                    //最后一笔核销完 订单仍存在已核销过的sku需要用户添加消费积分
                    if (order.PayType != Mc.Mall.Enum.PayType.NoSelect && order.TotalPrice2 > 0 && orderDetailPickUp.PickUpStatus == PickUpStatusEnum.ExpireRefounding)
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
                }
            }
            //判断是否设置了自提有效期时间
            if (orderDetailPickUp.Time > 0 || orderDetailPickUp.TimeType == PickUpTimeType.FixedInterval)
            {
                //修改提货提醒任务 如果是部分退款 orderDetailID状态为正常 如果是全退 则orderDetailID状态为删除
                //sku全退
                if (orderDetail.Quantity == orderDetail.BackQuantity)
                {
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.UpdateTask(order.MallID, order.ID, orderDetail.ID, Status.Deleted);
                }
                else
                { //部分退的情况，剩余部分还是需要提货提醒
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.UpdateTask(order.MallID, order.ID, orderDetail.ID, Status.Normal);
                }
            }

            //如果是自动退款完成 添加日志 
            if (orderDetailPickUp.PickUpStatus == PickUpStatusEnum.ExpirePartRefound
                || orderDetailPickUp.PickUpStatus == PickUpStatusEnum.ExpireRefound)
            {

                var log = new DeliveryLog
                {
                    DeliveryCouponID = orderDetailPickUp.DeliveryCouponID,
                    MallID = orderDetailPickUp.MallID,
                    ShopID = orderDetailPickUp.ShopID,
                    OrderDetailID = orderDetailPickUp.OrderDetailID,
                    OrderID = orderDetailPickUp.OrderID,
                    OperationTime = DateTime.Now,
                    OperatorID = 0,
                    OperatorName = "系统操作",
                    Quantity = backQuantity,
                    OperationType = DeliveryOperationType.AutoRefunded
                };
                log.GetRemark();
                deliveryLogRep.Insert(log);
            }
        }

        /// <summary>
        /// 防止订单的自提明细不全 退款的时候找不到最后一笔 订单处理不了 
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="orderDetailPickUps"></param>
        /// <returns></returns>
        private List<OrderDetailPickUp> AddorderDetailPickUp(List<OrderDetail> orderDetails, List<OrderDetailPickUp> orderDetailPickUps)
        {
            List<OrderDetailPickUp> list = new List<OrderDetailPickUp>();
            var productPickUpConfigs = ProductPickUpConfigBusiness.GetInstance.GetList(orderDetails.Select(o => o.ProductID).ToList());
            var ids = productPickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(ids);
            foreach (var item in orderDetails)
            {
                var info = orderDetailPickUps.FirstOrDefault(o => o.OrderID == item.OrderID && o.OrderDetailID == item.ID);
                if (info != null)
                {
                    list.Add(info);
                }
                else
                {
                    var config = productPickUpConfigs.FirstOrDefault(o => o.ProductID == item.ProductID) ?? new ProductPickUpConfig();
                    var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == config.StorePickUpConfigID) ?? new StorePickUpConfigBModel();
                    list.Add(new OrderDetailPickUp
                    {
                        MallID = item.MallID,
                        OrderDetailID = item.ID,
                        OrderID = item.OrderID,
                        Quantity = item.Quantity,
                        ProductID = item.ProductID,
                        PropertyValueIds = item.PropertyValueIds,
                        ShopID = item.ShopID,
                        PickUpStatus = PickUpStatusEnum.UnUse,
                        CreateTime = DateTime.Now,
                        Creator = "",
                        CreatorID = 0,
                        UpdateTime = DateTime.Now,
                        Updator = "",
                        UpdatorID = 0,
                        ProvinceID = shopPickUp.PID,
                        ProvinceName = shopPickUp.PText,
                        CityID = shopPickUp.CID,
                        CityName = shopPickUp.CText,
                        DistrictID = shopPickUp.AID,
                        DistrictName = shopPickUp.AText,
                        Address = shopPickUp.Address
                    });
                }

            }

            return list;
        }

        /// <summary>
        /// 根据订单Id集合获取对应的退单集合
        /// </summary>
        /// <param name="orderIds">订单Id集合</param>
        /// <returns></returns>
        public List<ReturnOrder> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ReturnOrderRep.GetListByOrderIds(orderIds).ToList();
            }
        }

        /// <summary>
        /// 保存退单明细  -老逻辑，整单退款
        /// </summary>
        /// <param name="uid"></param>
        private void CancelOrderPromotionDetail(OrderDetail orderDetail, OrderDetail returnOrderDetail, ReturnOrder returnOrder)
        {
            var orderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            if (orderPromotionDetail == null || orderPromotionDetail.PromotionItems == null)
            {
                return;
            }

            var returnOrderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == returnOrderDetail.ID && o.ReturnOrderID == returnOrder.ID && o.Type == OrderPromotionDetailType.OrderBack);
            if (returnOrderPromotionDetail == null || returnOrderPromotionDetail.PromotionItems == null)
            {
                return;
            }
            orderPromotionDetail.PromotionItems.ForEach(x =>
            {
                var info = returnOrderPromotionDetail.PromotionItems.FirstOrDefault(o => o.CouponCode == x.CouponCode && o.Type == x.Type && o.VCode == x.VCode);
                if (info != null)
                {
                    x.SubPromotionPrice += info.BackPromotionPrice;
                    x.SubPromotionPoints += info.BackPromotionPoints;
                    x.BackPromotionPrice -= info.BackPromotionPrice;
                    x.BackPromotionPoints -= info.BackPromotionPoints;
                }
            });
            orderPromotionDetailRep.UpdateOne(o => o.ID == orderPromotionDetail.ID, orderPromotionDetail);
        }

        /// <summary>
        /// 创建退款单
        /// 改方法应该与shopping.mpapi中的同名方法内容保持一致
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="user"></param>
        /// <param name="orderReturn"></param>
        /// <param name="orderReturn"></param>
        public ResponseModel<string> CreateRefund(Order order, long uid, string uName, ReturnOrder orderReturn, OrderTrade orderTrade, int backQuantity = 0, int backTotalQuantiy = 0, int quantity = 0, bool isReturnPostFee = false)
        {
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                var initRebateRefundDataRes = InitRebateRefundData(order, orderReturn, orderTrade, backQuantity, backTotalQuantiy, quantity, isReturnPostFee, uid, uName);

                foreach (var item in initRebateRefundDataRes.Data.Item1)
                {
                    //抖店订单仅做记录，所以售后时不跟支付中心交互
                    if (order.DataSource != DataSource.DouDian)
                    {
                        var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(item);
                        if (refundResponse.Code != (int)CodeEnum.Success)
                        {
                            res.Code = CodeEnum.Error.GetValue();
                            res.Message = refundResponse.Message;
                            return res;
                        }
                        res.Data = refundResponse.Data.RefundId;
                    }
                    //创建退款退款生成的退款单记录
                    AddReturnOrderRecord(order.MallID, order.ShopID, orderReturn.ID, item);
                }

                if (initRebateRefundDataRes.Code == CodeEnum.Success.GetValue())
                {
                    if (initRebateRefundDataRes.Data.Item2.Count > 0)
                    {
                        tradeRebateReturnRep.InsertBatch(initRebateRefundDataRes.Data.Item2);
                    }
                    if (initRebateRefundDataRes.Data.Item3.Count > 0)
                    {
                        orderDetailRebateRep.InsertBatch(initRebateRefundDataRes.Data.Item3);
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = ex.Message;
                return res;
            }

            return res;
        }

        /// <summary>
        /// 初始化退款时 分账退还记录，状态为Apply, 需要等退款回调通知时，才从TradeRebate中减掉退还金额
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnAmount"></param>
        /// <param name="isReturnPostFee"></param>
        /// <param name="refundRequest"></param>
        /// <returns></returns>
        private ResponseModel<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>> InitRebateRefundData(Order order, ReturnOrder returnOrder, OrderTrade orderTrade, int backQuantity, int backTotalQuantiy, int quantity, bool isReturnPostFee, long uid, string uName)
        {
            ResponseModel<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>> res = new ResponseModel<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>>();

            List<NewRefundRequest> NewRefundRequestList = new List<NewRefundRequest>();
            List<TradeRebateReturn> TradeRebateReturnList = new List<TradeRebateReturn>();
            List<OrderDetailRebate> OrderDetailRebateList = new List<OrderDetailRebate>();

            var isCombinePay = orderTrade.IsCombinePay && order.DataSource != DataSource.TiktokApplet;//是否合单支付的

            var returnAmountTotal = returnOrder.ReturnAmount;
            var returnedJDSendPostFee = (order.TransportFormType == TransportFormType.JDSend || order.TransportFormType == TransportFormType.JDProduct) && isReturnPostFee ? order.PostFee : 0;//退还的京东速配运费 还有京东自营 2022-01-07
            var returnedShopPostFee = order.TransportFormType != TransportFormType.JDSend && order.TransportFormType != TransportFormType.JDProduct && isReturnPostFee ? order.PostFee : 0;//退还的普通运费

            var refundRequest = new NewRefundRequest()
            {
                RefundNo = returnOrder.RefundNo,
                OrderNo = isCombinePay ? order.TradeRebateNo : order.OrderTradeNo,//如果是合单支付，那么这里应该取合单支付的单号
                Amount = isCombinePay ? returnAmountTotal - returnedJDSendPostFee : returnAmountTotal,//如果是合单支付，京东速配运费需要单独退
                OperatorUserId = uid,
                OperatorName = uName,
                RefundDes = returnOrder.ReturnReason
            };

            //退款金额必须大于0
            if (refundRequest.Amount > 0)
            {
                NewRefundRequestList.Add(refundRequest);
            }

            #region 基础数据校验
            if (isCombinePay == false)
            {
                res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);
                return res;
            }

            var tradeRebate = tradeRebateRep.Get(x => x.TradeRebateNo == order.TradeRebateNo && x.TradeRebateType == TradeRebateType.Shop, readPreference: ReadPreference.PrimaryPreferred);
            if (tradeRebate == null)
            {
                res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);
                return res;
            }
            #endregion

            #region 合单时，保存一条TradeRebateReturn合单退还数据

            var TRReturnNo = AutoIncrementedBusiness.GetInstance.GetTRReturnNo(order.MallID, order.ShopID);
            refundRequest.SharingReturnNo = TRReturnNo;

            #region 计算补差回退金额

            var orderPromotionDetails = orderPromotionDetailRep.Get(x => x.ReturnOrderID == returnOrder.ID && x.Type == OrderPromotionDetailType.OrderBack, readPreference: ReadPreference.PrimaryPreferred);

            decimal scBackAmount = 0;
            if (orderPromotionDetails != null && orderPromotionDetails.PromotionItems.Count > 0)
            {
                scBackAmount = orderPromotionDetails.PromotionItems.Sum(x => x.BackSCAmount);
            }

            if (scBackAmount > 0)
            {
                var SubsibyReturnNo = autoIncrementedRep.GetSubsibyReturnNo(order.MallID, order.ShopID);
                refundRequest.SubsidyReturnEntity = new SubsidyReturnEntity()
                {
                    SubsidyReturnNo = SubsibyReturnNo,
                    SubsidyReturnAmount = scBackAmount,
                    ReturnAmountFromProportion = false,//电商补差回退金额不能交由支付中心来计算，因为电商的补差回退与退款的金额不存在绝对的关联
                    SubsidyReturnDescription = "电商补差回退"
                };
            }

            #endregion

            TradeRebateReturn tradeRebateReturn = new TradeRebateReturn()
            {
                TRReturnNo = TRReturnNo,
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderID = order.ID,
                OrderReturnID = returnOrder.ID,
                OrderDetailID = returnOrder.OrderDetailID,
                RefundNo = returnOrder.RefundNo,
                TradeRebateID = tradeRebate.ID,
                ReturnAmount = returnAmountTotal - returnedJDSendPostFee,
                TRReturnStatus = TRReturnStatus.Apply,
                TRReturnType = TRReturnType.Shop
            };

            if (tradeRebateReturn.ReturnAmount > 0)
            {
                TradeRebateReturnList.Add(tradeRebateReturn);
            }

            #endregion

            #region 分账时，分账退还逻辑块

            List<SharingReturn> sharingReturnDataList = new List<SharingReturn>();//退还分账使用

            var isShared = false;//是否分佣过

            if (isShared)
            {
                #region 计算各分账账号退还金额

                var oDRebateList = orderDetailRebateRep.GetList(x => x.OrderDetailID == returnOrder.OrderDetailID && x.RebateRecordType == RebateRecordType.Rebate, readPreference: ReadPreference.PrimaryPreferred);
                var ODRebateMain = oDRebateList.FirstOrDefault(x => x.IsMainAccount);

                var oDRebateReturnList = orderDetailRebateRep.GetList(x => x.OrderDetailID == returnOrder.OrderDetailID && x.RebateRecordType == RebateRecordType.RebateReturn, readPreference: ReadPreference.PrimaryPreferred);

                foreach (var oDRebate in oDRebateList)
                {
                    var oDRebateReturnL = oDRebateReturnList.Where(x => x.SubMchId == oDRebate.SubMchId).ToList();

                    var returnRate = backQuantity / quantity * 100;//按数量计算分账退还比例
                    var returnAmount = Math.Floor(Convert.ToDecimal(oDRebate.Amount * Convert.ToDecimal(returnRate))) / 100;

                    if (backTotalQuantiy == quantity)
                    {
                        returnAmount = oDRebate.Amount - oDRebateReturnL.Sum(x => x.ReturnAmount);//如果是最后一笔退款，则直接将剩余分账金额全部退还
                    }

                    #region 生成一条sharingReturnData， 用户支付中心退款
                    SharingReturn sharingReturn = new SharingReturn()
                    {
                        MchId = oDRebate.SubMchId + "",
                        ShopId = oDRebate.SubShopId,
                        ReturnAmount = returnAmount,
                    };

                    sharingReturnDataList.Add(sharingReturn);
                    #endregion

                    #region 记录一条类型为RebateReturn的交易分账明细数据
                    OrderDetailRebate orderDetailRebate = new OrderDetailRebate()
                    {
                        OrderDetailID = returnOrder.OrderDetailID,
                        TRReturnNo = TRReturnNo,
                        SubMchId = oDRebate.SubMchId,
                        SubShopId = oDRebate.SubShopId,
                        SubMchName = oDRebate.SubMchName,
                        Amount = oDRebate.Amount,
                        ReturnAmount = returnAmount,
                        IsMainAccount = oDRebate.IsMainAccount,
                        RebateRecordType = RebateRecordType.RebateReturn
                    };
                    OrderDetailRebateList.Add(orderDetailRebate);
                    #endregion
                }

                #endregion

                #region 退运费 仅包含普通运费， 京东速配的运费需要单独处理
                if (returnedShopPostFee > 0)
                {
                    //如果是普通物流运费，则需要计入到商户对应主账号退还
                    sharingReturnDataList.ForEach(x =>
                    {
                        if (x.MchId == ODRebateMain.SubMchId + "" && x.ShopId == ODRebateMain.SubShopId)
                        {
                            x.ReturnAmount += returnedShopPostFee;
                        }
                    });
                }

                #endregion
            }

            refundRequest.SharingReturnData = sharingReturnDataList;

            #endregion

            #region 合单时，京东速配运费退还

            //京东速配运费对应的交易分账记录
            var tradeRebate_JDPostFee = tradeRebateRep.Get(x => x.OrderTradeID == order.OrderTradeID && x.TradeRebateType == TradeRebateType.JDSendPostFee, readPreference: ReadPreference.PrimaryPreferred);

            if (returnedJDSendPostFee > 0)
            {
                var newRefndNo = AutoIncrementedBusiness.GetInstance.GetJDSendPostFeeRefundNo(returnOrder.MallID);
                var newTRReturnNo = AutoIncrementedBusiness.GetInstance.GetTRReturnNo(order.MallID, order.ShopID);

                #region 生成一条新的退款支付请求

                var refundRequest_JDPostFee = new NewRefundRequest()
                {
                    RefundNo = newRefndNo,
                    OrderNo = tradeRebate_JDPostFee.TradeRebateNo,//京东速配运费退还时，应该从支付时对应的收款账号
                    Amount = returnedJDSendPostFee,
                    OperatorUserId = uid,
                    OperatorName = uName,
                    RefundDes = "合单支付时，京东速配运费退还",
                    SharingReturnNo = newTRReturnNo
                };

                NewRefundRequestList.Add(refundRequest_JDPostFee);

                #endregion

                #region 生成一条新的退款记录

                TradeRebateReturn tradeRebateReturn_JDPostFee = new TradeRebateReturn()
                {
                    TRReturnNo = newTRReturnNo,
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    OrderID = order.ID,
                    OrderReturnID = returnOrder.ID,
                    RefundNo = newRefndNo,
                    RefRefundNo = returnOrder.RefundNo,
                    TradeRebateID = tradeRebate_JDPostFee.ID,
                    ReturnAmount = returnedJDSendPostFee,
                    TRReturnStatus = TRReturnStatus.Apply,
                    TRReturnType = TRReturnType.JDSendPostFee
                };

                TradeRebateReturnList.Add(tradeRebateReturn_JDPostFee);

                #endregion
            }

            #endregion

            res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);

            return res;
        }

        /// <summary>
        /// 生成退单数据
        /// 改方法应该与shopping.api中的同名方法内容保持一致
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="mallConfig"></param>
        /// <param name="mallId"></param>
        /// <param name="backQuantity"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="shop"></param>
        /// <param name="returnNote"></param>
        /// <param name="returnReason"></param>
        /// <param name="addInType">1：C端申请退款，2：自动退款</param>
        /// <returns></returns>
        public ResponseModel<Tuple<ReturnOrder, OrderDetail, bool>> initReturnOrders(Order order, OrderDetail orderDetail, MallConfig mallConfig, long mallId
            , int backQuantity, long uid, string uName, ShopShowConfig shop, string returnNote, string returnReason
            , bool isAllProgress = false, bool noReturnPostFee = false, int addInType = 0)
        {
            ResponseModel<Tuple<ReturnOrder, OrderDetail, bool>> result = new ResponseModel<Tuple<ReturnOrder, OrderDetail, bool>>();
            bool isReturnPostFee = false;

            #region 保存退单申请相关信息
            DateTime nowTime = DateTime.Now;

            ReturnOrder returnOrder = new ReturnOrder()
            {
                ApplyReturnTime = nowTime,
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                OrderNo = order.OrderNo,
                RefundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(mallId),
                ShopName = shop.ShopName,
                ReturnNote = returnNote,
                ReturnReason = returnReason,
                Status = Mc.Mall.Enum.Status.Normal,
                //ReturnOrderStatus = ReturnOrderStatus.Request,
                ReturnOrderStatus = (addInType == 1 || order.DataSource == DataSource.TiktokApplet) ? ReturnOrderStatus.Request : ReturnOrderStatus.WaitReturn,//自动退款时，退款单状态直接修改为已经退款
                MallID = mallId,
                ShopID = order.ShopID,
                UID = uid,
                CreateTime = nowTime,
                UpdateTime = nowTime,
                Updator = uName,
                UpdatorID = uid,
                ReturnAmount = 0,//退款金额需要在下面综合计算
                ReturnBonus = 0, //退还积分需要在下面综合计算
                ReturnOrderType = order.OrderStatus == OrderStatus.Payed ? ReturnOrderType.ReturnAmount : ReturnOrderType.ReturnProduct,//是受理前的申请退款，还是受理后的申请售后
                ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Request,
                GroupID = order.GroupID,
                SourceMallID = order.SourceMallID,
                SourceShopID = order.SourceShopID
            };

            OrderDetail returnOrderDetail = null;
            #endregion

            using (UnitOfWork work = new UnitOfWork())
            {
                //保存对应退单的订单详细
                var tuple = SaveReturnOrderDetail(uid, orderDetail.ID, backQuantity, work, addInType);
                returnOrderDetail = tuple.Item1;
                work.Save();

                #region 退还金额和积分处理
                order.BackTotalPoints += Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.BackTotalPrice += Convert.ToDecimal(returnOrderDetail.BackPrice);
                returnOrder.ReturnAmount = Convert.ToDecimal(returnOrderDetail.BackPrice);
                returnOrder.ReturnBonus = Convert.ToDecimal(returnOrderDetail.BackPoints);
                //returnOrderDetail = work.OrderDetailRep.GetList(x => x.SourceOrderDetailID == orderDetail.ID && x.OrderMode == OrderMode.ReplenishOrder).OrderByDescending(x => x.CreateTime).FirstOrDefault();
                returnOrder.ReturnOrderDetailID = returnOrderDetail.ID;

                order.TotalPoints2 = order.TotalPoints2 - Convert.ToDecimal(returnOrderDetail.BackPoints);
                order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus.Value;
                order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
                order.BackParkingFee += returnOrderDetail.BackParkingFee;
                order.IsRefunding = true;//表示当前订单正在退款

                #endregion

                var orderHistory = OrderBusiness.GetInstance.AddOld(order.ID, uid, uName);
                OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, uName, "创建猫酷退款单", OrderOperateType.Refund_Create);

                //修改订单退单数据
                var res = work.OrderRep.ApplyRefundOrder(uid, uName, order.ID, order.BackTotalPoints, order.BackTotalPrice, order.TotalPoints2, order.BackParkingFee, isAllProgress);

                if (res != 1)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                    return result;
                }
                //修改订单明细数据
                var BackQuantity = orderDetail.BackQuantity += returnOrderDetail.BackQuantity;
                var BackPrice = orderDetail.BackPrice += returnOrderDetail.BackPrice;
                var BackPoints = orderDetail.BackPoints += returnOrderDetail.BackPoints;
                var SubTotalPrice2 = orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                var SubTotalPoints2 = orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                orderDetail.BackParkingFee += returnOrderDetail.BackParkingFee;
                var resOD = work.OrderDetailRep.ApplyRefundOrderDetail(uid, uName, orderDetail.ID, BackQuantity, BackPrice, BackPoints, SubTotalPrice2, SubTotalPoints2, orderDetail.BackParkingFee, isAllProgress);
                if (resOD != 1)
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "申请退款失败，请刷新页面或联系系统管理员";
                    return result;
                }

                #region 退运费处理
                isReturnPostFee = noReturnPostFee == false ? IsReturnPostFee(work, order, returnOrderDetail, false) : false;//判断是否退运费
                if (isReturnPostFee)
                {
                    order.BackTotalPrice += order.PostFee;
                    returnOrder.ReturnAmount += order.PostFee; //退还运费金额    
                    if (order.PostFeeToBonus.HasValue)//退还运费积分
                    {
                        returnOrder.ReturnBonus += order.PostFeeToBonus.Value;
                    }
                }
                #endregion

                work.ReturnOrderRep.Add(returnOrder);
                work.OrderRep.Update(order);
                work.Save();
                //保存订单变更记录
                if (tuple.Item2 != null && tuple.Item2.PromotionItems.Count > 0)
                {
                    tuple.Item2.OrderID = returnOrder.OrderID;
                    tuple.Item2.ReturnOrderID = returnOrder.ID;
                    tuple.Item2.OrderDetailId = returnOrderDetail.ID;
                    tuple.Item2.Updator = uName;
                    tuple.Item2.UpdatorID = uid;
                    tuple.Item2.OrderNo = returnOrderDetail.OrderNo;
                    orderPromotionDetailRep.Insert(tuple.Item2);
                }
                //保存订单变更记录
                OrderBusiness.GetInstance.AddNew(orderHistory);
            }

            result.Data = new Tuple<ReturnOrder, OrderDetail, bool>(returnOrder, returnOrderDetail, isReturnPostFee);

            return result;
        }

        /// <summary>
        /// 保存退单明细  - 仅用于自动退款
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <param name="work"></param>
        /// <param name="addInType"></param>
        private Tuple<OrderDetail, OrderPromotionDetail> SaveReturnOrderDetail(long uid, long orderDetailId, int backQuantity, UnitOfWork work, int addInType)
        {
            //获取订单明细
            var orderDetail = work.OrderDetailRep.Get(orderDetailId);
            var tuple = GetBackPrice(orderDetail, backQuantity);
            //生成退款单明细数据
            var returnOrderDetail = new OrderDetail()
            {
                BackPoints = tuple.Item3,
                //BackPrice = Convert.ToDouble(orderDetail.SalePrice) * Convert.ToDouble(backQuantity),
                BackPrice = tuple.Item1,
                BackQuantity = backQuantity,
                ClientRemark = orderDetail.ClientRemark,
                DiscountPrice = orderDetail.DiscountPrice,
                ExpensesType = orderDetail.ExpensesType,
                InventoryThirdType = orderDetail.InventoryThirdType,
                MallID = orderDetail.MallID,
                MarketPrice = orderDetail.MarketPrice,
                //OrderDetailStatus = OrderDetailStatus.Refunding,
                OrderDetailStatus = addInType == 1 ? OrderDetailStatus.Refunding : OrderDetailStatus.RefundAudited,//自动退款时，直接将状态修改为退款已审核
                OrderID = orderDetail.OrderID,
                OrderMode = OrderMode.ReplenishOrder,
                OrderNo = orderDetail.OrderNo,
                OrderProcessState = orderDetail.OrderProcessState,
                OrderTradeID = 0,
                OrderTradeNo = "",
                Points = orderDetail.Points,
                Price = orderDetail.Price,
                ProductCode = orderDetail.ProductCode,
                ProductPrepaidType = orderDetail.ProductPrepaidType,
                ProductID = orderDetail.ProductID,
                ProductName = orderDetail.ProductName,
                ProductRemark1 = orderDetail.ProductRemark1,
                ProductRemark2 = orderDetail.ProductRemark2,
                ProductSpecCode = orderDetail.ProductSpecCode,
                PropertyIds = orderDetail.PropertyIds,
                PropertyNames = orderDetail.PropertyNames,
                PropertyValueIds = orderDetail.PropertyValueIds,
                PropertyValueNames = orderDetail.PropertyValueNames,
                Quantity = orderDetail.Quantity,
                SalePrice = orderDetail.SalePrice,
                ShopID = orderDetail.ShopID,
                SourceOrderDetailID = orderDetail.ID,
                Status = Mc.Mall.Enum.Status.Normal,
                SubTotalPoints = 0,
                SubTotalPoints2 = 0,
                SubTotalPrice = 0,
                SubTotalPrice2 = 0,
                UID = uid,
                VipCode = orderDetail.VipCode,
                OrlSalePoint = orderDetail.OrlSalePoint,
                OrlSalePrice = orderDetail.OrlSalePrice,
                BackParkingFee = orderDetail.ParkingFee * backQuantity / orderDetail.Quantity,
                SourceShopID=orderDetail.SourceShopID,
                SourceMallID=orderDetail.SourceMallID,
            };
            var orderreturnDetail = work.OrderDetailRep.Add(returnOrderDetail);
            return new Tuple<OrderDetail, OrderPromotionDetail>(orderreturnDetail, tuple.Item2);

        }

        /// <summary>
        /// 计算退款金额 新逻辑
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <returns></returns>
        private Tuple<double, OrderPromotionDetail, double> GetBackPrice(OrderDetail orderDetail, int backQuantity)
        {
            if (!orderDetail.OrlSalePrice.HasValue)
            {

                return new Tuple<double, OrderPromotionDetail, double>(Convert.ToDouble(orderDetail.SalePrice) * Convert.ToDouble(backQuantity), null, Convert.ToDouble(orderDetail.Points) * Convert.ToDouble(backQuantity));
            }
            var orderPromoteDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            decimal price = 0;
            decimal points = 0;
            var promotionItems = new List<PromotionItem>();
            if (orderPromoteDetail != null)
            {
                decimal promotionPrice = orderPromoteDetail.PromotionItems.Sum(x => x.SubPromotionPrice);
                decimal promotionPoines = orderPromoteDetail.PromotionItems.Sum(x => x.SubPromotionPoints);
                //数据优惠金额都为0时，说明没有参与优惠，按照原来的逻辑来
                if (promotionPrice == 0 && promotionPoines == 0)
                {
                    var tup = GetBackPriceAndPoints(orderDetail, backQuantity);
                    return new Tuple<double, OrderPromotionDetail, double>(tup.Item1, null, tup.Item2);
                }

                if (orderDetail.BackQuantity + backQuantity != orderDetail.Quantity)
                {
                    //若存在积分抵现，需要先把积分的部分减掉 再计算(本来兑换比例就不一样，不能一起计算)
                    decimal pointsCash = Math.Abs(orderPromoteDetail.PromotionItems.Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.SubPromotionPoints));
                    if (orderPromoteDetail.PromotionItems.Exists(x => x.Type == PromotionType.PointsCash))
                    {
                        orderDetail.SubTotalPoints -= pointsCash;
                    }
                    orderPromoteDetail.PromotionItems.ForEach(x =>
                    {
                        var backPromotionPrice = Math.Floor(x.PromotionPrice * backQuantity * 100 / orderDetail.Quantity) / 100;
                        var backPromotionPoints = Math.Floor(x.PromotionPoints * backQuantity * 100 / orderDetail.Quantity) / 100;

                        var backSCAmount = Math.Floor(x.SCAmount * backQuantity * 100 / orderDetail.Quantity) / 100;

                        //积分动态抵扣需要额外计算
                        if (x.Type == PromotionType.PointsCash)
                        {
                            var rate = Math.Floor(backPromotionPrice / x.RateMoney);//需要等比例
                            backPromotionPrice = rate * x.RateMoney;
                            backPromotionPoints = rate * x.RatePoints;
                            backSCAmount = Math.Floor(x.SCAmount * backPromotionPrice / x.PromotionPrice) / 100;
                        }

                        promotionItems.Add(new PromotionItem
                        {
                            CouponCode = x.CouponCode,
                            CouponID = x.CouponID,
                            BackPromotionPrice = backPromotionPrice,
                            BackPromotionPoints = backPromotionPoints,
                            BackSCAmount = backSCAmount,
                            RefId = x.RefId,
                            RefItemId = x.RefItemId,
                            OpenBudget = x.OpenBudget,
                            ShopIds = x.ShopIds,
                            Type = x.Type,
                            VCode = x.VCode
                        });
                        x.SubPromotionPrice = x.SubPromotionPrice - backPromotionPrice;
                        x.SubPromotionPoints = x.SubPromotionPoints - backPromotionPoints;
                        x.SubSCAmount = x.SubSCAmount - backSCAmount;

                        x.BackPromotionPrice += backPromotionPrice;
                        x.BackPromotionPoints += backPromotionPoints;
                        x.BackSCAmount += backSCAmount;
                    });

                    price = Math.Ceiling(orderDetail.SubTotalPrice * 100 * backQuantity / orderDetail.Quantity) / 100;
                    points = Math.Ceiling(orderDetail.SubTotalPoints * backQuantity / orderDetail.Quantity);
                    //还原回去
                    if (orderPromoteDetail.PromotionItems.Exists(x => x.Type == PromotionType.PointsCash))
                    {
                        orderDetail.SubTotalPoints += pointsCash;
                    }
                    if (promotionItems.Exists(x => x.Type == PromotionType.PointsCash))
                    {
                        points += Math.Abs(promotionItems.Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.BackPromotionPoints));
                    }
                }
                else
                {
                    orderPromoteDetail.PromotionItems.ForEach(x =>
                    {
                        promotionItems.Add(new PromotionItem
                        {
                            CouponCode = x.CouponCode,
                            CouponID = x.CouponID,
                            BackPromotionPrice = x.SubPromotionPrice,
                            BackPromotionPoints = x.SubPromotionPoints,
                            BackSCAmount = x.SubSCAmount,
                            RefId = x.RefId,
                            RefItemId = x.RefItemId,
                            OpenBudget = x.OpenBudget,
                            ShopIds = x.ShopIds,
                            Type = x.Type,
                            VCode = x.VCode
                        });
                        x.BackPromotionPrice = x.SubPromotionPrice;
                        x.BackPromotionPoints = x.SubPromotionPoints;
                        x.BackSCAmount = x.SubSCAmount;

                        x.SubPromotionPrice = 0;
                        x.SubPromotionPoints = 0;
                        x.SubSCAmount = 0;
                    });
                    price = Convert.ToDecimal(orderDetail.SubTotalPrice2);
                    points = Convert.ToDecimal(orderDetail.SubTotalPoints2);
                }
                if (orderPromoteDetail != null && orderPromoteDetail.PromotionItems.Count > 0)
                    orderPromotionDetailRep.UpdateOne(o => o.ID == orderPromoteDetail.ID, orderPromoteDetail);
                var info = new OrderPromotionDetail();
                info.CreateTime = DateTime.Now;
                info.Type = OrderPromotionDetailType.OrderBack;
                info.UpdateTime = DateTime.Now;
                info.PromotionItems = promotionItems;
                info.MallID = orderDetail.MallID;
                info.ShopID = orderDetail.ShopID;
                return new Tuple<double, OrderPromotionDetail, double>(Convert.ToDouble(price), info, Convert.ToDouble(points));
            }
            else
            {
                var tup = GetBackPriceAndPoints(orderDetail, backQuantity);
                return new Tuple<double, OrderPromotionDetail, double>(tup.Item1, null, tup.Item2);
            }
        }

        /// <summary>
        /// 获取退款金额与积分
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <returns>Item1 退款金额 Item 退款积分</returns>
        private Tuple<double, double> GetBackPriceAndPoints(OrderDetail orderDetail, int backQuantity)
        {
            //判断是否时最后一笔
            bool isLast = false;
            double price = 0;
            double points = 0;
            if (backQuantity == orderDetail.Quantity - orderDetail.BackQuantity)
            {
                isLast = true;
            }
            price = isLast ? orderDetail.SubTotalPrice2 : Convert.ToDouble(Math.Floor(orderDetail.SubTotalPrice * backQuantity * 100 / orderDetail.Quantity) / 100);
            points = isLast ? orderDetail.SubTotalPoints2 : Convert.ToDouble(Math.Floor(orderDetail.SubTotalPoints * backQuantity / orderDetail.Quantity));
            return new Tuple<double, double>(price, points);
        }

        /// <summary>
        /// 退款申请的短信通知
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="userName"></param>
        /// <param name="orderNo"></param>
        /// <param name="orderReturnSmsTemplate"></param>
        private void SendByReturn(long mallID, long uid, string mobile, string userName, string orderNo, string orderReturnSmsTemplate)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(mobile))
                {
                    if (string.IsNullOrWhiteSpace(userName))
                    {
                        var orderUser = UserBusiness.GetInstance.GetByUID(uid, mallID);
                        if (orderUser != null)
                        {
                            userName = orderUser.GetName();
                        }
                    }
                    var smsTemplate = string.Format(orderReturnSmsTemplate, userName, orderNo);
                    SmsHelper.SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms()
                    {
                        MallID = mallID,
                        Mobile = mobile,
                        Message = smsTemplate,
                        SmsSendType = SmsHelper.SmsSendType.Content
                    });
                }
            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// 退款时，进行消费积分退还
        /// </summary>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <param name="order">订单实体</param>
        /// <param name="orderReturn">退单实体</param>
        public void ReturnConsume(bool isForce, Order order, ReturnOrder orderReturn, OrderTrade orderTrade)
        {
            if (!order.IsConsumed || orderReturn.ReturnAmount <= 0)
            {
                return;
            }

            try
            {
                decimal SerialNumberWeak_Amount = order.TotalPrice;
                var consumeTask = consumeTaskRep.GetList(o => o.OrderID == order.ID).OrderByDescending(o => o.UpdateTime).FirstOrDefault();
                if (consumeTask != null && consumeTask.TotalPrice != 0)
                {
                    SerialNumberWeak_Amount = consumeTask.TotalPrice;
                }
                //调用消费积分接口，进行消费积分退还
                ClientUserContractModel.ReturnConsumeForOpenRequest request2 = new ClientUserContractModel.ReturnConsumeForOpenRequest()
                {
                    SerialNumberWeak = new ClientUserContractModel.SerialNumberWeak()
                    {
                        MallID = order.MallID,
                        ShopID = order.ShopID,
                        TradeSerialNo = orderTrade.PayOrderID,
                        TradeTime = orderTrade.PayDateTime.Value,
                        Amount = Convert.ToDouble(SerialNumberWeak_Amount),
                    },
                    ReturnAmount = Convert.ToDouble(orderReturn.ReturnAmount),
                    ReturnSerialNo = orderReturn.RefundNo,
                    Channel = Mc.ClientUser.Enum.ReturnChannelType.BonusMall,
                    IsAmountDifference = true,
                };

                ClientUserContractModel.ReturnConsumeResponse ReturnConsumeResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpen(request2);

                if (ReturnConsumeResponse.Code != 1 && !isForce)
                {
                    throw new Exception("该用户存在线上消费积分，退款需扣除已发放积分，请尽快与商场联系(Code:" + ReturnConsumeResponse.Code + ")");
                }

            }
            catch (Exception)
            {
                return;//失败时继续执行
            }
        }

    }
}
