using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.Service.Repository;
using System;
using ShoppingMall.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using ShoppingMall.Enum;
using ShoppingMallService.Business;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMallService.Business.MallShop;
using ShoppingMall.Entity.Other;
using ShoppingMallService.Business.Task;
using ShoppingMallService.Business.Custom;
using ShoppingMallService.Business.Custom.YOD;
using ShoppingMall.Web.Util;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMallService.Business.Other;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Service.Repository.Mongo.Custom.Curve;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMallService.Business.BatchCustom;
using ShoppingMall.Web.Util.Custom;
using ShoppingMallService.Business.Model;
using ShoppingMall.Service.Repository.Mongo.BatchCustom;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using Mc.PayCenter.Protocol.Std;
using ShoppingMall.Service.DouYinApplet;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 支付中心 相关Service
    /// </summary>
    public class PayCenterService
    {
        #region GetInstance
        private static Lazy<PayCenterService> _lazy = new Lazy<PayCenterService>(() => { return new PayCenterService(); });
        public static PayCenterService GetInstance
        {
            get { return _lazy.Value; }
        }
        private PayCenterService() { }
        #endregion

        #region 仓储
        ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();

        /// <summary>
        /// 京东国际海库创建发货单任务仓储
        /// </summary>
        private JDHKCreateDeliveryTaskRepository jdhkCreateDeliveryTaskRep => RepositoryContainer.Resolve<JDHKCreateDeliveryTaskRepository>();

        /// <summary>
        /// 订单用户选择 预约相关数据记录
        /// </summary>
        private OrderPrePickUpRecordRepository orderPrePickUpRecordRep => RepositoryContainer.Resolve<OrderPrePickUpRecordRepository>();

        /// <summary>
        /// 海库清关任务表 仓储
        /// </summary>
        private JDHKCustomDeclareTaskRepository jdhkCustomDeclareTaskRep => RepositoryContainer.Resolve<JDHKCustomDeclareTaskRepository>();


        /// <summary>
        /// 第三方订单自主创建任务
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository thirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        private BatchCustomOrderEventRepository batchCustomOrderEventRep => RepositoryContainer.Resolve<BatchCustomOrderEventRepository>();

        private WxUploadOrderInfoTaskRepository wxUploadOrderInfoTaskRep => RepositoryContainer.Resolve<WxUploadOrderInfoTaskRepository>();

        private MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();
        #endregion

        #region 订单支付完成 回调

        /// <summary>
        /// 订单支付完成回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> PayCallBack(AppPayNewNotify payNotify)
        {

            PayType payType = (PayType)payNotify.PayChannel;
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            string payInfo = JsonConvert.SerializeObject(payNotify, settings);
            OrderBusiness.GetInstance.SetOrderLog("订单分账支付完成回调方法", string.Format("进入回调方法，开始执行回调逻辑，支付信息是：{0}", payInfo));
            ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>();
            try
            {
                //判断是否为指定续费单
                if (payNotify.OrderNo.ToLower().StartsWith("reo"))
                {
                    return RenewOrderCallBack(payNotify, payType);
                }
                #region 基本数据 获取 和 校验
                var orderTrade = OrderBusiness.GetInstance.GetOrderTradeByOrderTradeNo(payNotify.OrderNo);
                if (orderTrade == null)
                {
                    OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("找不到订单交易数据,支付信息是：{0}", payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "找不到订单号";
                    return response;
                }
                //防止支付金额遭非法篡改，所以在此处比对金额
                if (orderTrade.TotalAmount != payNotify.Amount)
                {
                    OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("支付平台返回的金额与实际金额对不上,支付信息是：{0}", payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "订单处理异常！原因：支付金额非法";
                    return response;
                }
                //防止在正式环境中，此接口被重复调用
                if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay)
                {
                    OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("此订单已支付完成，无需重复通知,支付信息是：{0}", payInfo));
                    response.Message = "此订单已支付完成，无需重复通知";
                    return response;
                }
                //获取对应的订单集合
                var orderList = OrderBusiness.GetInstance.GetListByTradeId(orderTrade.ID);
                if (orderList == null || orderList.Count == 0)
                {
                    OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("根据orderTrade.ID（{0}）没有获取到OrderList，支付信息是：{1}", orderTrade.ID, payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "未获取到对应订单数据";
                    return response;
                }
                //获取对应的订单明细集合
                var orderDetailList = OrderBusiness.GetInstance.GetDetailListByTradeId(orderTrade.ID);
                if (orderDetailList == null || orderDetailList.Count == 0)
                {
                    OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("根据orderTrade.ID（{0}）没有获取到orderDetailList，支付信息是：{1}", orderTrade.ID, payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "未获取到对应订单明细数据";
                    return response;
                }

                var isCustom = CustomHelper.IsCustomOrder(orderList.FirstOrDefault().OrderType);
                Dictionary<string, TradeRebate> tradeRebateList = new Dictionary<string, TradeRebate>();
                if (!isCustom)
                {
                    //验证tradeRebate
                    var tradeRebateNoList = payNotify.OrderPayNotify != null ? payNotify.OrderPayNotify.Select(x => x.OrderNo).ToList() : new List<string>();
                    if (tradeRebateNoList.Count > 0 && orderTrade.IsCombinePay)
                    {
                        tradeRebateList = OrderBusiness.GetInstance.GetTradeRebateByTradeRebateNoList(tradeRebateNoList).ToDictionary(x => x.TradeRebateNo);
                        foreach (var orderPayNotify in payNotify.OrderPayNotify)
                        {
                            //验证是否一一对应
                            if (tradeRebateList.ContainsKey(orderPayNotify.OrderNo) == false)
                            {
                                OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("根据orderPayNotify.OrderNo（{0}）没有获取到tradeRebate，支付信息是：{1}", orderTrade.ID, payInfo));
                                response.Code = CodeEnum.Error.GetValue();
                                response.Message = "未获取到对应对应tradeRebate数据";
                                return response;
                            }

                            //验证trdeRebate上商户维度的金额是否一致
                            if (tradeRebateList[orderPayNotify.OrderNo].Amount != orderPayNotify.Amount)
                            {
                                OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("支付平台返回的商户维度金额与实际金额对不上,支付信息是：{0}", payInfo));
                                response.Code = CodeEnum.Error.GetValue();
                                response.Message = "订单处理异常！原因：商户维度支付金额非法";
                                return response;
                            }
                        }
                    }
                }

                #endregion

                #region 支付成功通知过来时，可能该订单已被定时任务取消，此处做判断及后续处理
                var cancelResponse = CancelRefund(orderTrade, orderList, tradeRebateList);//TODO:需要接入批量退款接口
                if (!cancelResponse.Data)
                {
                    response.Code = cancelResponse.Code;
                    response.Message = cancelResponse.Message;
                    return response;
                }
                #endregion

                orderTrade.PaymentTradeNo = payNotify.TransactionId;
                orderTrade.OrderPayStatus = OrderPayStatus.Payed;
                orderTrade.PayDateTime = payNotify.PaymentTime;
                orderTrade.PayPrice = payNotify.Amount;
                orderTrade.PayType = payType;

                #region 合单支付时，更新tradeRebate表中的transactionId
                if (!isCustom && orderTrade.IsCombinePay && payNotify.OrderPayNotify != null)
                {
                    foreach (var orderPayNotify in payNotify.OrderPayNotify)
                    {
                        var tradeRebate = tradeRebateList[orderPayNotify.OrderNo];
                        OrderBusiness.GetInstance.UpdateTradeRebateTransactionid(tradeRebate.ID, orderPayNotify.TransactionId);
                    }
                }
                #endregion


                //只修改未支付的订单交易表的状态为已支付且只会修改对应的这一条
                int updateOrderTradeCount = OrderBusiness.GetInstance.CashPayOrderTrade(orderTrade.MallID, orderTrade.ID, payNotify.OrderNo, payNotify.Amount, payType, OrderPayStatus.Payed, payNotify.TransactionId, payNotify.PaymentTime);
                if (updateOrderTradeCount != 1)
                {
                    OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("CashPayOrderTrade修改失败（updateOrderTradeCount：{0}），支付信息是：{1}", updateOrderTradeCount, payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "OrderTrade支付状态修改失败";
                    return response;
                }
                #region 自提相关

                List<long> mallIds = new List<long>() { orderTrade.MallID };
                mallIds.AddRange(orderList.Where(x => x.SourceMallID > 0).Select(x => x.SourceMallID).ToList());
                List<long> shopIds = orderDetailList.Select(o => o.ShopID).ToList();
                shopIds.AddRange(orderList.Where(x => x.SourceShopID > 0).Select(x => x.SourceShopID).ToList());
                long groupId = orderList.Where(x => x.GroupID > 0).FirstOrDefault()?.GroupID ?? 0;

                var shopBaseConfigs = ShopBaseConfigBusiness.GetInstance.GetListByShopIds(groupId, mallIds, shopIds);
                var productPickUpConfigs = ProductPickUpConfigBusiness.GetInstance.GetList(orderDetailList.Select(o => o.ProductID).ToList());
                #endregion
                List<CustomOrderDetail> cOrderDetails = new List<CustomOrderDetail>();
                if (isCustom)
                {
                    var orderIds = orderList.Select(x => x.ID).ToList();
                    cOrderDetails = CustomOrderBussiness.GetInstance.GetOrderDetails(orderIds);
                }
                var prePickUpRecords = orderPrePickUpRecordRep.GetRecords(orderTrade.MallID, orderTrade.ID);
                foreach (Order order in orderList)
                {
                    var orderDetails = orderDetailList.Where(o => o.OrderID == order.ID).ToList();
                    var isCouponOrder = orderDetails.Any(x => x.ProductPrepaidType == ProductPrepaidType.Coupon);//是否为电子券订单

                    var orderHistory = OrderBusiness.GetInstance.AddOld(order.ID, orderTrade.UID, order.UserName);

                    //累积商品规格的销售数 SaleCount
                    ProductBusiness.GetInstance.UpdateProductSpecSaleCount(order.ID);

                    DateTime dt = DateTime.Now;
                    order.OrderStatus = OrderStatus.Payed;
                    order.OrderPayStatus = OrderPayStatus.Payed;
                    order.Status = Status.Normal;
                    order.PayTime = payNotify.PaymentTime;
                    order.PayType = payType;

                    #region 享库存| JD江湖订单| JD开普勒订单 | 电子券 非拼团订单，支付成功后，直接置为已受理
                    //|| order.ProductSource3TP == ProductSource3TP.JDCPT 京东开普勒订单改为下单支付2小时后再去调用开普勒订单创建接口，所以此处可以退款
                    if (order.ProductSource3TP == ProductSource3TP.XKCUN || order.ProductSource3TP == ProductSource3TP.JD
                         || order.ProductSource3TP == ProductSource3TP.JDWorldwide
                        || order.ProductSource3TP == ProductSource3TP.JDVOP || (isCouponOrder && order.OrderType != OrderType.Group)
                        || (order.ProductSource3TP == ProductSource3TP.AllinPay && order.OrderType != OrderType.Group))
                    {
                        order.OrderStatus = OrderStatus.Accepted;
                    }
                    #endregion

                    #region 拼团订单，需要修改拼团订单状态和拼团参与表数据状态
                    if (order.OrderType == OrderType.Group) { GroupBusiness.GetInstance.JoinGroupByOrderNo(order.OrderNo); }

                    #endregion

                    //修改订单状态为已支付/已受理
                    OrderBusiness.GetInstance.UpdateStatus(order);
                    //创建提货券
                    var deliveryCoupon = OrderBusiness.GetInstance.CreateItemCoupon(order, dt);

                    OrderBusiness.GetInstance.AddNew(orderHistory);

                    #region 分销生成任务表，该任务优先级比较高，需要放在前面，优先生成
                    var exsitDisOrderDetail = orderDetails.Exists(x => x.DAID > 0 && string.IsNullOrEmpty(x.DistributionNo) == false);
                    if (exsitDisOrderDetail) { DistributionBusiness.GetInstance.AddCreateTask(order.ID); }

                    #endregion

                    #region 自提明细
                    AddOrderPickUpDetail(order, deliveryCoupon, orderDetails, shopBaseConfigs, productPickUpConfigs, prePickUpRecords);
                    #endregion
                    //第三方商品自主下单，目前仅支持JD
                    OrderBusiness.GetInstance.ThirdPartyOrderBuyTaskAdd(order, payInfo);

                    // 添加相关任务
                    AddTask(order, isCouponOrder, orderDetails, orderDetailList, productPickUpConfigs, shopBaseConfigs);

                    //抖音码订单处理
                    TiktokOrderService.GetInstance.SetTiktokCodeOrder(order, orderDetails, payNotify.PaymentTime);

                    // 若为定制单需要更新定制单的状态
                    UpdateCustomOrder(order, payType, payNotify, 0, "支付回调");

                }

                if (isCustom)
                {
                    //分销添加钱包信息
                    CustomOrderBussiness.GetInstance.CreateDrpVaultCreateTask(orderTrade, orderList.FirstOrDefault());
                    //更新分账交易记录
                    CustomOrderBussiness.GetInstance.UpdateDrpSubAccount(orderTrade);

                    // 保存订单交易信息 (仅分销订单)
                    SaveDrpShopPay(orderList, payNotify);

                    //订单支付成功添加批次号统计任务
                    SaveBatchSaleTask(cOrderDetails, orderList.FirstOrDefault());
                }
                //支付完成，保存订单信息到MongoDB
                OrderBusiness.GetInstance.AddOrderRecorded(orderTrade.ID, orderList);

                #region 自提订单发送C端推送消息
                //自提并且没有开启备货功能
                ClientMessageTaskBusiness.GetInstance.AddTask(orderList.Where(o => o.DeliverType == DeliverType.StorePickup && !o.IsOpenStockUp).ToList());
                #endregion

                // 删除未支付订单逾期自动取消任务
                OrderBusiness.GetInstance.DelUnPayOrderCancelTask(orderList);

                // 添加支付成功事件
                OrderEventTaskBusiness.GetInstance.AddTask(orderTrade.MallID, orderTrade.ID, OrderEventType.Paid);

                //支付完成，更新优惠明细
                OrderBusiness.GetInstance.UpdateOrderPromotion(orderList);

                //添加打印小票任务
                CustomOrderBussiness.GetInstance.SavePrintTicketTask(orderList);

                //添加微信发货信息录入任务
                AddWxUploadTask(orderList);
            }
            catch (Exception ex)
            {
                OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("执行方法报错，错误信息是：{0}，支付信息{1}", ex.Message, payInfo));
                response.Code = CodeEnum.Error.GetValue();
                response.Message = ex.ToString();
            }
            return response;
        }


        /// <summary>
        /// 添加微信发货信息录入任务
        /// </summary>
        /// <param name="orderList"></param>
        private void AddWxUploadTask(List<Order> orderList)
        {
            //都是物流的话就走发货的时候上传
            if (orderList.All(x => x.DeliverType == DeliverType.Logistics))
            {
                return;
            }
            var order = orderList.Where(x => x.TotalPrice > 0).FirstOrDefault();
            var mallConfig = mallConfigRep.Get(x => x.MallID == order.MallID);
            if (!mallConfig.WxOrderUpload || !DataDict.CAN_UPLOAD_PAYTYPELIST.Contains(order.PayType))
            {
                return;
            }
            WxUploadOrderInfoTask task = new WxUploadOrderInfoTask(order.MallID, order.ShopID, order.ID, order.OrderNo, orderList.Count == 1 ? DateTime.Now.AddHours(2) : DateTime.Now);
            wxUploadOrderInfoTaskRep.Insert(task);
        }

        private void SaveBatchSaleTask(List<CustomOrderDetail> cOrderDetails, Order order)
        {
            if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation)
            {
                return;
            }
            var tasks = new List<ProductSaleTask>();
            foreach (var cOrderDetail in cOrderDetails)
            {
                for (int i = 0; i < cOrderDetail.Quantity; i++)
                {
                    tasks.Add(new ProductSaleTask(cOrderDetail.MallID, cOrderDetail.ShopID, cOrderDetail.ProductID, SaleType.Order, cOrderDetail.ID, cOrderDetail.PropertyValueIds, ""));
                }
            }

            if (tasks.Count > 0)
            {
                productSaleTaskRep.InsertBatch(tasks);
            }
        }

        /// <summary>
        /// 电商订单支付用户信息（仅分销使用）
        /// </summary>
        /// <param name="orderList"></param>
        /// <param name="payNotify"></param>
        private void SaveDrpShopPay(List<Order> orderList, AppPayNewNotify payNotify)
        {
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    foreach (var order in orderList)
                    {
                        if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation) { continue; }
                        var drpOrderPay = work.DrpShopPayRep.Get(x => x.ProjectID == order.MallID && x.TradeID == order.OrderTradeID && x.OrderID == order.ID);
                        if (drpOrderPay != null) { continue; }
                        drpOrderPay = new DrpShopPay(order.MallID, order.OrderTradeID, order.ID, order.UID, payNotify.Buyer);
                        work.DrpShopPayRep.Insert(drpOrderPay);
                        work.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                //保存暂不处理
                return;
            }

        }

        /// <summary>
        /// 续费单回调  转库需要猫管家 确认流程
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        private ResponseModel<CodeEnum> RenewOrderCallBack(AppPayNewNotify payNotify, PayType payType)
        {
            var result = new ResponseModel<CodeEnum>();
            var renewOrder = RenewOrderBussiness.GetInstance.GetRenewOrder(payNotify.OrderNo);
            if (renewOrder == null)
            {
                result.Code = -1;
                result.Message = "未找到对应的续费单";
                return result;
            }
            if (renewOrder.OrderType == Enum.Custom.RenewOrderType.Renew)
            {
                RenewOrderBussiness.GetInstance.RenewCallBack(renewOrder);
                // 更新续费单
                RenewOrderBussiness.GetInstance.UpdateRenewOrder(renewOrder, payNotify.PaymentTime, payType, payNotify.TransactionId, payNotify.Amount);
                //添加酒窖单过期任务
                CustomBusiness.GetInstance.SaveCellarExpireTask(renewOrder.MallID, renewOrder.CellarID, renewOrder.ExpireTime);
            }
            else if (renewOrder.OrderType == Enum.Custom.RenewOrderType.Change || renewOrder.OrderType == Enum.Custom.RenewOrderType.PartChange)
            {
                // 更新续费单
                RenewOrderBussiness.GetInstance.UpdateRenewOrder(renewOrder, payNotify.PaymentTime, payType, payNotify.TransactionId, payNotify.Amount);
                RenewOrderBussiness.GetInstance.UpdateNewCellar(renewOrder);
                CustomOrderTransferBussiness.GetInstance.UpdateStatus(renewOrder);
                //添加酒窖单过期任务
                CustomBusiness.GetInstance.SaveCellarExpireTask(renewOrder.MallID, renewOrder.NewCellarID);
            }
            else
            {
                result.Code = -1;
                result.Message = $"续费单类型不正确:{renewOrder.OrderType}";
                return result;
            }

            return result;
        }



        /// <summary>
        /// 更新定制单支付状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="payType"></param>
        /// <param name="paymentTime"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        private void UpdateCustomOrder(Order order, PayType payType, AppPayNewNotify payNotify, long updatorID, string updator)
        {
            if (!CustomHelper.IsCustomOrder(order.OrderType)) { return; }
            List<string> transactionIds = payNotify?.OrderPayNotify?.Select(x => x.TransactionId).ToList() ?? new List<string>();
            if (transactionIds.Count == 0 && !string.IsNullOrWhiteSpace(payNotify.TransactionId))
            {
                transactionIds.Add(payNotify.TransactionId);
            }
            CustomOrderBussiness.GetInstance.UpdateOrderPayStatus(order, payType, payNotify.PaymentTime, transactionIds, updatorID, updator);
            CustomOrderBussiness.GetInstance.SaveDrpAgentOrderTask(order);
            CustomOrderBussiness.GetInstance.SaveTitleStatsTask(order.MallID, order.ID);
        }

        /// <summary>
        /// 订单支付回调添加相关任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="isCouponOrder"></param>
        /// <param name="orderDetails"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="productPickUpConfigs"></param>
        /// <param name="shopBaseConfigs"></param>
        private void AddTask(Order order, bool isCouponOrder, List<OrderDetail> orderDetails, List<OrderDetail> orderDetailList, List<ProductPickUpConfig> productPickUpConfigs, List<ShopBaseConfig> shopBaseConfigs)
        {
            #region 用户下单提醒任务
            ShopMessageSendTaskBusiness.GetInstance.Add(new Entity.ShopMessage.ShopMessageSendTask
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderId = order.ID
            });

            #endregion

            #region 订单推入MQ任务

            PostSaleToMQTaskBusiness.GetInstance.AddTask(order.ID);

            #endregion

            #region 商户微信模板消息推送
            var shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.ShopID == order.ShopID);
            if (shopBaseConfig != null && shopBaseConfig.IsOpenMgMessage)
            {
                MPMessageTaskBusiness.GetInstance.SetMPMessageTaskForOrder(order, orderDetailList.Where(o => o.OrderID == order.ID).ToList());
            }
            #endregion

            #region 电子券订单，需要生成发券任务

            if (isCouponOrder)
            {
                // 电子券参与拼团时，券需要在拼团成功后发券
                if (order.OrderType != OrderType.Group && !orderDetails.Exists(x => x.ProductPlatform == ProductPlatformEnum.TiktokCode))
                {
                    var pidList = orderDetails.Select(x => x.ProductID).Distinct().ToList();
                    OrderCouponBusiness.GetInstance.AddTask(order.ID, pidList);
                }

                AddCouponPickUpDetail(order, orderDetails, productPickUpConfigs);
            }

            #endregion

            #region 支付成功后，生成分账任务，只有实际产生金钱支付时，才需要对其分账（电子券商品目前不做分账）
            AddBrokerageShareTask(order, orderDetails);
            #endregion

            #region 添加京东全球购相关任务
            AddJDWorldwideTask(order);
            #endregion
        }

        private void AddJDWorldwideTask(Order order)
        {
            if (order.ProductSource3TP != ProductSource3TP.JDWorldwide)
            {
                return;
            }

            //添加支付单清关任务
            jdhkCustomDeclareTaskRep.Add(order.MallID, order.ID, ProductSource3TP.JDWorldwide);

            //添加第三方订单自主创建任务【其它的都是在下单时候加】
            ThirdPartyOrderBuyTask tpobTask = new ThirdPartyOrderBuyTask()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ProductSource3TPP = ProductSource3TP.JDWorldwide,
                CreatorID = order.UID,
                Creator = order.UserName,
                CreateTime = DateTime.Now,
            };
            tpobTask.CreatorID = tpobTask.UpdatorID = order.UID;
            tpobTask.Creator = tpobTask.Updator = order.UserName;
            tpobTask.CreateTime = tpobTask.UpdateTime = DateTime.Now;

            thirdPartyOrderBuyTaskRep.Add(tpobTask);
        }

        /// <summary>
        /// 添加分账任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        private void AddBrokerageShareTask(Order order, List<OrderDetail> orderDetailList)
        {
            //只有实际产生金钱支付时，才需要对其分账（电子券商品目前不做分账）--虚拟商品也不抽佣
            if (order.TotalPrice2 <= 0 || order.DeliverType == DeliverType.Coupon || order.DeliverType==DeliverType.Virtual)
            {
                return;
            }

            //VOP分账
            if (order.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                BrokerageShareBusiness.GetInstance.AddVopShareTask(order.MallID, order.ShopID, order.ID, order.ChannelID, orderDetailList);
            }
            else //标准分账
            {
                BrokerageShareBusiness.GetInstance.AddShareTask(order.MallID, order.ShopID, order.ID, order.ChannelID, orderDetailList);
            }

            #region 新增京东国际（海库）相关任务
            if (order.ProductSource3TP == ProductSource3TP.JDInternational)
            {
                //创建京东海库创建发货单任务表
                jdhkCreateDeliveryTaskRep.Add(order.MallID, order.ID);
            }
            #endregion
        }

        #region 回调失败时，实现自动退款

        /// <summary>
        /// 支付成功通知过来时，防止订单已经被定时任务给取消了
        /// 此处在订单取消后，直接发起自动退款，走取消订单流程
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="orderList"></param>
        /// <returns></returns>
        private ResponseModel<bool> CancelRefund(OrderTrade orderTrade, List<Order> orderList, Dictionary<string, TradeRebate> tradeRebateList = null)
        {
            //Data：是否需要接着执行下面的流程（true：需要接着执行，false：不需要，直接返回）
            ResponseModel<bool> response = new ResponseModel<bool>();

            var cancelOrder = orderList.FirstOrDefault(x => x.Status != Status.Normal);
            if (cancelOrder == null)
            {
                response.Data = true;
                return response;
            }

            response.Data = false;

            #region 生成退款单

            if (orderTrade.IsCombinePay == false)
            {
                response = CommonRefund(orderTrade, cancelOrder);
                if (response.Code != CodeEnum.Success.GetValue())
                {
                    return response;
                }
            }
            else
            {
                response = RebateRefund(orderTrade, cancelOrder, tradeRebateList);
                if (response.Code != CodeEnum.Success.GetValue())
                {
                    return response;
                }
            }

            #endregion

            #region 保存自动退款的流水
            OrderTradeDetail tradeDetail = new OrderTradeDetail()
            {
                MallID = orderTrade.MallID,
                MemberPay = false,
                TradePipelineType = TradePipelineType.AutoRefund,
                OrderTradeID = orderTrade.ID,
                OrderTradeNo = orderTrade.OrderTradeNo,
                UpdateTime = DateTime.Now,
                PayType = orderTrade.PayType,
                TotalAmount = orderTrade.TotalAmount
            };
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderTradeDetailRep.Add(tradeDetail);
            }
            #endregion

            return response;
        }

        /// <summary>
        /// 常规退款
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="cancelOrder"></param>
        /// <returns></returns>
        private ResponseModel<bool> CommonRefund(OrderTrade orderTrade, Order cancelOrder)
        {
            ResponseModel<bool> response = new ResponseModel<bool>();

            var refundRequest = new Mc.PayCenter.Protocol.Std.RefundRequest()
            {
                RefundNo = orderTrade.OrderTradeNo + "_1",
                OrderNo = orderTrade.OrderTradeNo,
                Amount = orderTrade.TotalAmount,
                OperatorUserId = cancelOrder.UID,
                OperatorName = cancelOrder.UserName,
                RefundDes = String.Format("订单（{0}）处于{1}状态，做自动退款处理", cancelOrder.OrderNo, cancelOrder.Status.GetDescription())
            };
            var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(refundRequest);
            if (refundResponse.Code != (int)CodeEnum.Success)
            {
                //如果失败了，重复调用一次
                refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(refundRequest);
                if (refundResponse.Code != (int)CodeEnum.Success)
                {
                    response.Code = refundResponse.Code;
                    response.Message = refundResponse.Message;
                    return response;
                }
            }

            return response;
        }

        /// <summary>
        /// 合单支付退款- 如果支付中心提供批量接口，可考虑接入
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="orders"></param>
        /// <param name="tradeRebateList">Key=TradeRebateNo</param>
        /// <returns></returns>
        private ResponseModel<bool> RebateRefund(OrderTrade orderTrade, Order cancelOrder, Dictionary<string, TradeRebate> tradeRebateList)
        {
            ResponseModel<bool> response = new ResponseModel<bool>();

            List<NewRefundRequest> NewRefundRequestList = new List<NewRefundRequest>();
            var allTradeRebateList = tradeRebateList.Select(x => x.Value).ToList();

            var refundDes = String.Format("订单（{0}）处于{1}状态，做自动退款处理", cancelOrder.OrderNo, cancelOrder.Status.GetDescription());

            for (int i = 0; i < allTradeRebateList.Count; i++)
            {
                var tradeRebate = allTradeRebateList[i];
                var refundRequest = new NewRefundRequest()
                {
                    RefundNo = orderTrade.OrderTradeNo + "_" + (i + 1),
                    OrderNo = tradeRebate.TradeRebateNo,
                    Amount = tradeRebate.Amount,
                    OperatorUserId = cancelOrder.UID,
                    OperatorName = cancelOrder.UserName,
                    RefundDes = refundDes
                };

                #region 非京东速配运费的交易单，需要退还分账金额
                List<SharingReturn> sharingReturnDataList = new List<SharingReturn>();//退还分账使用

                var isShared = false;//是否分佣过
                if (tradeRebate.TradeRebateType == TradeRebateType.Shop && isShared)
                {
                    var odRebateList = TradeRebateBusiness.GetInstance.GetODRebateList(tradeRebate.TradeRebateNo);

                    foreach (var orderDetailRebate in odRebateList)
                    {
                        SharingReturn sharingReturn = new SharingReturn()
                        {
                            MchId = orderDetailRebate.SubMchId + "",
                            ShopId = orderDetailRebate.SubShopId,
                            ReturnAmount = orderDetailRebate.Amount,//全额退
                        };
                        sharingReturnDataList.Add(sharingReturn);
                    }

                }

                refundRequest.SharingReturnData = sharingReturnDataList;
                #endregion

                NewRefundRequestList.Add(refundRequest);
            }

            #region 循环发起支付中心退款

            foreach (var item in NewRefundRequestList)
            {
                var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(item);
                if (refundResponse.Code != (int)CodeEnum.Success)
                {
                    //如果失败了，重复调用一次
                    refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(item);
                    if (refundResponse.Code != (int)CodeEnum.Success)
                    {
                        response.Code = refundResponse.Code;
                        response.Message = "自动退款失败，接口返回：" + refundResponse.Message.ToString();
                        return response;
                    }
                }
            }

            #endregion

            return response;
        }

        #endregion

        #endregion

        #region 退款完成 回调
        /// <summary>
        /// 退款完成回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <param name="updateName"></param>
        /// <param name="isLock"></param>
        /// <param name="isOffline"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> RefundCallBack(RefundNotifyRequest refundNotify, string updateName = "支付中心", bool isLock = false, bool isOffline = false)
        {
            return ReturnOrderBusiness.GetInstance.RefundCallBack(refundNotify, updateName, isLock, isOffline);
        }

        #endregion

        #region 自提明细
        /// <summary>
        /// 订单添加自提明细
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderDetails"></param>
        /// <param name="shopBaseConfigs"></param>
        /// <param name="productPickUpConfigs"></param>
        private void AddOrderPickUpDetail(Order order, DeliveryCoupon deliveryCoupon, List<OrderDetail> orderDetails, List<ShopBaseConfig> shopBaseConfigs, List<ProductPickUpConfig> productPickUpConfigs, List<OrderPrePickUpRecord> prePickUpRecords)
        {
            //如果拼团订单暂不生成自提明细
            if (order.DeliverType != DeliverType.StorePickup || order.OrderType == OrderType.Group)
            {
                return;
            }
            if (order.OrderType == OrderType.TakeOut)
            {
                AddOrderPickUpDetailForRepast(order, deliveryCoupon, orderDetails, shopBaseConfigs, prePickUpRecords);
                return;
            }
            var list = new List<OrderDetailPickUp>();
            var ids = productPickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            if (prePickUpRecords != null & prePickUpRecords.Count > 0) {
                ids.AddRange(prePickUpRecords.Select(x => x.PickUpAddrID).ToList());
            }
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(ids);
            foreach (var item in orderDetails)
            {
                ShopBaseConfig shopBaseConfig = null;
                if (item.SourceMallID > 0)
                {
                    shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.MallID == item.SourceMallID && o.ShopID == item.SourceShopID);
                }
                //else if (item.ShopID > BusinessConfig.VirtulShopID)
                //{
                //    shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.MallID == 0 && o.ShopID == item.SourceShopID);
                //}
                else
                {
                    shopBaseConfig = shopBaseConfigs.FirstOrDefault(o => o.MallID == item.MallID && o.ShopID == item.ShopID);
                }


                //无数据或者自提备货开启了 需要备货的时候再生成
                if (shopBaseConfig != null && shopBaseConfig.IsOpenStockUp)
                {
                    continue;
                }
                DateTime? TimeExp = null;
                var config = productPickUpConfigs.FirstOrDefault(o => o.ProductID == item.ProductID) ?? new ProductPickUpConfig();
                if (config.Time != 0 && config.StorePickUpConfigID != 0 && config.TimeType != PickUpTimeType.FixedInterval)
                {
                    TimeExp = config.TimeType == PickUpTimeType.Day ? DateTime.Now.AddDays(config.Time) : DateTime.Now.AddHours(config.Time);
                }
                var pickUpStartDate = config.TimeType != PickUpTimeType.FixedInterval ? DateTime.Now : config.BeginTime.Value;
                var pickUpExpire = config.TimeType != PickUpTimeType.FixedInterval ? TimeExp : config.EndTime.Value;
                TimeSpan? preStartTime = null;
                TimeSpan? preEndTime = null;
                DateTime? prePickUpDate = null;
                long storePickUpConfigID = config.StorePickUpConfigID;
                if (config.TimeType == PickUpTimeType.PreBookHour || config.TimeType == PickUpTimeType.PreBookDay)
                {
                    var prePickUpModel = prePickUpRecords.FirstOrDefault(x => x.ProductID == item.ProductID);
                    if (prePickUpModel == null) { continue; }
                    //preStartTime = TimeSpan.Parse(prePickUpModel.PickUpStartTime);
                    //preEndTime = TimeSpan.Parse(prePickUpModel.PickUpEndTime);
                    //prePickUpDate = DateTime.Now.AddDays(prePickUpModel.PickUpDay);
                    //pickUpStartDate = DateTime.Now;
                    //pickUpExpire = prePickUpDate.Value.Date + preEndTime.Value;
                    //pickUpExpire = config.TimeType == PickUpTimeType.PreBookHour ? pickUpExpire.Value.AddHours(config.Time) : pickUpExpire.Value.AddDays(config.Time);
                    storePickUpConfigID = prePickUpModel.PickUpAddrID;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == storePickUpConfigID) ?? new StorePickUpConfigBModel();
                list.Add(new OrderDetailPickUp
                {
                    ProductID = item.ProductID,
                    CreateTime = DateTime.Now,
                    Creator = item.Updator,
                    CreatorID = item.UpdatorID,
                    MallID = item.MallID,
                    OrderDetailID = item.ID,
                    OrderID = item.OrderID,
                    OverDueType = config.OverDueType,
                    PickUpStartDate = pickUpStartDate,
                    PickUpStatus = PickUpStatusEnum.UnUse,
                    PropertyValueIds = item.PropertyValueIds,
                    Quantity = item.Quantity - item.BackQuantity,
                    ShopID = item.ShopID,
                    StorePickUpConfigID = storePickUpConfigID,
                    Time = config.Time,
                    TimeType = config.TimeType,
                    UpdateTime = DateTime.Now,
                    Updator = item.Updator,
                    UpdatorID = item.UpdatorID,
                    DeliveryCouponID = deliveryCoupon.ID,
                    PickUpExpire = pickUpExpire,
                    PrePickUpDate = prePickUpDate,
                    PrePickUpStart = preStartTime,
                    PrePickUpEnd = preEndTime,
                    ProvinceID = shopPickUp.PID,
                    ProvinceName = shopPickUp.PText,
                    CityID = shopPickUp.CID,
                    CityName = shopPickUp.CText,
                    DistrictID = shopPickUp.AID,
                    DistrictName = shopPickUp.AText,
                    Address = shopPickUp.Address
                });
            }
            if (list.Count > 0)
            {
                OrderDetailPickUpBusiness.GetInstance.InsertBatchByList(list);
                //判断是否设置了自提有效期时间
                if (list.Where(o => o.Time > 0 || o.TimeType == PickUpTimeType.FixedInterval).Count() > 0)
                {
                    //添加自提提醒任务
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.AddTask(order);
                }
            }
        }

        /// <summary>
        /// 餐饮商品 自提信息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="deliveryCoupon"></param>
        /// <param name="orderDetails"></param>
        /// <param name="shopBaseConfigs"></param>
        /// <param name="prePickUpRecords"></param>
        private void AddOrderPickUpDetailForRepast(Order order, DeliveryCoupon deliveryCoupon, List<OrderDetail> orderDetails, List<ShopBaseConfig> shopBaseConfigs, List<OrderPrePickUpRecord> prePickUpRecords)
        {
            if (order.OrderType != OrderType.TakeOut)
            {
                return;
            }
            var shopBaseConfig = shopBaseConfigs.FirstOrDefault();
            ShopPickUpConfig config = new ShopPickUpConfig();
            long storePickUpConfigID = 0;
            var deliveryInfo = prePickUpRecords.FirstOrDefault();//餐饮订单都一样
            if (deliveryInfo.TransportForm == TransportFormType.JustInTime)
            {
                config = shopBaseConfig.ShopPickUpConfigs.FirstOrDefault(x => x.TimeType == PickUpTimeType.PreBookDay || x.TimeType == PickUpTimeType.PreBookHour);
                storePickUpConfigID = deliveryInfo.PickUpAddrID;
            }
            else if (deliveryInfo.TransportForm == TransportFormType.DineIn)
            {
                config = shopBaseConfig.ShopPickUpConfigs.FirstOrDefault(x => x.TimeType == PickUpTimeType.DineIn);
                storePickUpConfigID = config.PickUpConfigIDList.FirstOrDefault();
            }
            else if (deliveryInfo.TransportForm == 0)
            {
                config = shopBaseConfig.ShopPickUpConfigs.FirstOrDefault(x => x.TimeType == PickUpTimeType.PreBookHourToShop || x.TimeType == PickUpTimeType.PreBookDayToShop);
                storePickUpConfigID = config.PickUpConfigIDList.FirstOrDefault();
            }
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(new List<long>() { storePickUpConfigID });
            var list = new List<OrderDetailPickUp>();
            foreach (var item in orderDetails)
            {
                //无数据或者自提备货开启了 需要备货的时候再生成
                if (shopBaseConfig != null && shopBaseConfig.IsOpenStockUp)
                {
                    continue;
                }
                DateTime? TimeExp = null;

                if (config.Time != 0 && config.TimeType != PickUpTimeType.FixedInterval)
                {
                    TimeExp = (config.TimeType == PickUpTimeType.PreBookDay || config.TimeType == PickUpTimeType.PreBookDayToShop) ? DateTime.Now.AddDays(config.Time) : DateTime.Now.AddHours(config.Time);
                }
                var pickUpStartDate = DateTime.Now;
                var pickUpExpire = TimeExp;
                TimeSpan? preStartTime = null;
                TimeSpan? preEndTime = null;
                DateTime? prePickUpDate = null;

                preStartTime = TimeSpan.Parse(deliveryInfo.PickUpStartTime);
                preEndTime = TimeSpan.Parse(deliveryInfo.PickUpEndTime);
                prePickUpDate = DateTime.Now.AddDays(deliveryInfo.PickUpDay);
                pickUpStartDate = DateTime.Now;
                pickUpExpire = prePickUpDate.Value.Date + preEndTime.Value;
                pickUpExpire = (config.TimeType == PickUpTimeType.PreBookHour || config.TimeType == PickUpTimeType.PreBookHourToShop) ? pickUpExpire.Value.AddHours(config.Time) : pickUpExpire.Value.AddDays(config.Time);
                if (deliveryInfo.TransportForm == TransportFormType.DineIn)
                {
                    pickUpExpire = null;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == storePickUpConfigID) ?? new StorePickUpConfigBModel();
                list.Add(new OrderDetailPickUp
                {
                    ProductID = item.ProductID,
                    CreateTime = DateTime.Now,
                    Creator = item.Updator,
                    CreatorID = item.UpdatorID,
                    MallID = item.MallID,
                    OrderDetailID = item.ID,
                    OrderID = item.OrderID,
                    OverDueType = config.OverDueType,
                    PickUpStartDate = pickUpStartDate,
                    PickUpStatus = PickUpStatusEnum.UnUse,
                    PropertyValueIds = item.PropertyValueIds,
                    Quantity = item.Quantity - item.BackQuantity,
                    ShopID = item.ShopID,
                    StorePickUpConfigID = storePickUpConfigID,
                    Time = config.Time,
                    TimeType = config.TimeType,
                    UpdateTime = DateTime.Now,
                    Updator = item.Updator,
                    UpdatorID = item.UpdatorID,
                    DeliveryCouponID = deliveryCoupon.ID,
                    PickUpExpire = pickUpExpire,
                    PrePickUpDate = prePickUpDate,
                    PrePickUpStart = preStartTime,
                    PrePickUpEnd = preEndTime,
                    ProvinceID = shopPickUp.PID,
                    ProvinceName = shopPickUp.PText,
                    CityID = shopPickUp.CID,
                    CityName = shopPickUp.CText,
                    DistrictID = shopPickUp.AID,
                    DistrictName = shopPickUp.AText,
                    Address = shopPickUp.Address
                });
            }
            if (list.Count > 0)
            {
                OrderDetailPickUpBusiness.GetInstance.InsertBatchByList(list);
                //判断是否设置了自提有效期时间
                if (list.Where(o => o.Time > 0 || o.TimeType == PickUpTimeType.FixedInterval).Count() > 0)
                {
                    //添加自提提醒任务
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.AddTask(order);

                }
            }
        }
        #endregion

        #region 电子券 - 兑换点

        /// <summary>
        /// 电子券兑换点
        /// </summary>
        private void AddCouponPickUpDetail(Order order, List<OrderDetail> orderDetails, List<ProductPickUpConfig> productPickUpConfigs)
        {
            //该方法仅用于电子券兑换点生成
            if (order.DeliverType != DeliverType.Coupon)
            {
                return;
            }
            var list = new List<OrderDetailPickUp>();
            var ids = productPickUpConfigs.Select(x => x.StorePickUpConfigID).Distinct().ToList();
            var shopPickUps = StorePickUpConfigBusiness.GetInstance.GetListByIds(ids);
            foreach (var item in orderDetails)
            {
                var config = productPickUpConfigs.FirstOrDefault(o => o.ProductID == item.ProductID);
                if (config == null)
                {
                    continue;
                }
                var shopPickUp = shopPickUps.FirstOrDefault(x => x.ID == config.StorePickUpConfigID) ?? new StorePickUpConfigBModel();

                list.Add(new OrderDetailPickUp
                {
                    MallID = item.MallID,
                    ShopID = item.ShopID,
                    OrderID = item.OrderID,
                    OrderDetailID = item.ID,
                    ProductID = item.ProductID,
                    PropertyValueIds = item.PropertyValueIds,
                    Quantity = 0,

                    OverDueType = config.OverDueType,
                    PickUpStartDate = DateTime.Now,
                    PickUpStatus = PickUpStatusEnum.UnUse,
                    StorePickUpConfigID = config.StorePickUpConfigID,
                    Time = config.Time,
                    TimeType = config.TimeType,
                    DeliveryCouponID = 0,
                    PickUpExpire = null,

                    CreateTime = DateTime.Now,
                    Creator = item.Updator,
                    CreatorID = item.UpdatorID,
                    UpdateTime = DateTime.Now,
                    Updator = item.Updator,
                    UpdatorID = item.UpdatorID,
                    ProvinceID = shopPickUp.PID,
                    ProvinceName = shopPickUp.PText,
                    CityID = shopPickUp.CID,
                    CityName = shopPickUp.CText,
                    DistrictID = shopPickUp.AID,
                    DistrictName = shopPickUp.AText,
                    Address = shopPickUp.Address
                });
            }
            if (list.Count > 0)
            {
                OrderDetailPickUpBusiness.GetInstance.InsertBatchByList(list);
            }
        }

        #endregion

        #region 批量定制 - 支付回调

        /// <summary>
        /// 批量定制 - 支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> BatchCustomPayCallBack(AppPayNewNotify payNotify)
        {
            PayType payType = (PayType)payNotify.PayChannel;
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            string payInfo = JsonConvert.SerializeObject(payNotify, settings);
            OrderBusiness.GetInstance.SetOrderLog(" 批量定制支付完成回调方法", string.Format("进入回调方法，开始执行回调逻辑，支付信息是：{0}", payInfo));
            ResponseModel<CodeEnum> response = new ResponseModel<CodeEnum>();
            try
            {
                #region 基本数据 获取 和 校验
                var orderTrade = OrderBusiness.GetInstance.GetOrderTradeByOrderTradeNo(payNotify.OrderNo);
                if (orderTrade == null)
                {
                    OrderBusiness.GetInstance.SetOrderLog(" 批量定制支付完成回调方法", string.Format("找不到订单交易数据,支付信息是：{0}", payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "找不到订单号";
                    return response;
                }
                //防止支付金额遭非法篡改，所以在此处比对金额
                if (orderTrade.TotalAmount != payNotify.Amount)
                {
                    OrderBusiness.GetInstance.SetOrderLog(" 批量定制支付完成回调方法", string.Format("支付平台返回的金额与实际金额对不上,支付信息是：{0}", payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = " 批量定制处理异常！原因：支付金额非法";
                    return response;
                }
                //防止在正式环境中，此接口被重复调用
                if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay)
                {
                    OrderBusiness.GetInstance.SetOrderLog(" 批量定制支付完成回调方法", string.Format("此批量定制已支付完成，无需重复通知,支付信息是：{0}", payInfo));
                    response.Message = "此批量定制已支付完成，无需重复通知";
                    return response;
                }
                //获取对应的批量定制订单集合
                var orderList = BatchCustomOrderBussiness.GetInstance.GetListByTradeId(orderTrade.ID);
                if (orderList == null || orderList.Count == 0)
                {
                    OrderBusiness.GetInstance.SetOrderLog("批量定制支付完成回调方法", string.Format("根据orderTrade.ID（{0}）没有获取到BatchCustomOrderList，支付信息是：{1}", orderTrade.ID, payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "未获取到对应订单数据";
                    return response;
                }

                //获取对应的订单明细集合
                var orderIds = orderList.Select(x => x.ID).Distinct().ToList();
                var orderDetailList = BatchCustomOrderBussiness.GetInstance.GetDetailListByOrderIds(orderIds);
                if (orderDetailList == null || orderDetailList.Count == 0)
                {
                    OrderBusiness.GetInstance.SetOrderLog("批量定制订单支付完成回调方法", string.Format("根据orderIds（{0}）没有获取到BatchOrderDetailList，支付信息是：{1}", orderIds.ToString(), payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "未获取到对应订单明细数据";
                    return response;
                }
                #endregion

                orderTrade.PaymentTradeNo = payNotify.TransactionId;
                orderTrade.OrderPayStatus = OrderPayStatus.Payed;
                orderTrade.PayDateTime = payNotify.PaymentTime;
                orderTrade.PayPrice = payNotify.Amount;
                orderTrade.PayType = payType;

                //只修改未支付的订单交易表的状态为已支付且只会修改对应的这一条
                int updateOrderTradeCount = OrderBusiness.GetInstance.CashPayOrderTrade(orderTrade.MallID, orderTrade.ID, payNotify.OrderNo, payNotify.Amount, payType, OrderPayStatus.Payed, payNotify.TransactionId, payNotify.PaymentTime);
                if (updateOrderTradeCount != 1)
                {
                    OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("CashPayOrderTrade修改失败（updateOrderTradeCount：{0}），支付信息是：{1}", updateOrderTradeCount, payInfo));
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "OrderTrade支付状态修改失败";
                    return response;
                }

                foreach (BatchCustomOrder order in orderList)
                {
                    var orderDetails = orderDetailList.Where(x => order.ID == x.BCOrderID).ToList();

                    //积商品规格的销售数 SaleCount
                    BatchCustomOrderBussiness.GetInstance.UpdateProductSpecSaleCount(orderDetails);

                    DateTime dt = DateTime.Now;
                    order.BCOrderStatus = BCOrderStatus.Payed;
                    order.Status = Status.Normal;
                    order.PayTime = payNotify.PaymentTime;
                    order.PayType = payType;

                    //修改订单状态为已支付/已受理
                    BatchCustomOrderBussiness.GetInstance.UpdateStatus(order);
                    batchCustomOrderEventRep.Insert(new BatchCustomOrderEvent(order.MallID, order.BCOrderNo, BCOrderEvent.Payed));
                }

                //更新transactionIds
                List<string> transactionIds = payNotify?.OrderPayNotify?.Select(x => x.TransactionId).ToList() ?? new List<string>();
                if (transactionIds.Count == 0 && !string.IsNullOrWhiteSpace(payNotify.TransactionId))
                {
                    transactionIds.Add(payNotify.TransactionId);
                }
                BatchCustomOrderBussiness.GetInstance.UpdateDrpTransactionIds(orderTrade.ID, transactionIds);

                // 删除未支付订单逾期自动取消任务
                BatchCustomOrderBussiness.GetInstance.DelUnPayOrderCancelTask(orderIds);
            }
            catch (Exception ex)
            {
                OrderBusiness.GetInstance.SetOrderLog("订单支付完成回调方法", string.Format("执行方法报错，错误信息是：{0}，支付信息{1}", ex.Message, payInfo));
                response.Code = CodeEnum.Error.GetValue();
                response.Message = ex.ToString();
            }
            return response;
        }

        /// <summary>
        /// 支付回调(加密)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BCustomPayNotifyBySign(PayCallBackRequest request)
        {
            var result = new ResponseModel();
            var isOk = SignAndValidateHelper.Validate(request.Sign, request, "mallcoo_paycallback");
            if (!isOk)
            {
                result.Code = -1;
                result.Message = "验签失败";
                return result;
            }

            var req = new AppPayNewNotify();
            req.Amount = request.Amount;
            req.OrderNo = request.OrderNo;
            req.PayChannel = request.PayChannel;
            req.PaymentTime = request.PaymentTime;
            req.TransactionId = request.TransactionId;
            req.Header = request.Header;
            var response = BatchCustomPayCallBack(req);
            result.Code = response.Code;
            result.Message = response.Message;
            return result;
        }

        #endregion


        /// <summary>
        /// 支付回调(加密)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel PayNotifyBySign(PayCallBackRequest request)
        {
            var result = new ResponseModel();
            var isOk = SignAndValidateHelper.Validate(request.Sign, request, "mallcoo_paycallback");
            if (!isOk)
            {
                result.Code = -1;
                result.Message = "验签失败";
                return result;
            }

            var req = new AppPayNewNotify();
            req.Amount = request.Amount;
            req.OrderNo = request.OrderNo;
            req.PayChannel = request.PayChannel;
            req.PaymentTime = request.PaymentTime;
            req.TransactionId = request.TransactionId;
            req.Header = request.Header;
            var response = PayCenterService.GetInstance.PayCallBack(req);
            result.Code = response.Code;
            result.Message = response.Message;
            return result;
        }

        #region 批量定制-退款回调

        /// <summary>
        /// 批量下单退款回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <returns></returns>
        public ResponseModel BatchCustomRefundCallBack(AppRefundNotify refundNotify)
        {
            return BatchCustomReturnOrderBussiness.GetInstance.RefundCallBack(refundNotify, "", 0);
        }

        /// <summary>
        /// 批量下单退款回调--签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel BCustomRefundNotifySigned(RefundNotifyRequest request)
        {
            var refundNotify = new AppRefundNotify();
            refundNotify.Success = true;
            refundNotify.RefundTime = request.RefundTime;
            refundNotify.RefundNo = request.RefundNo;
            refundNotify.RefundId = request.RefundId;
            refundNotify.TransactionId = request.TransactionId;
            return BatchCustomReturnOrderBussiness.GetInstance.RefundCallBack(refundNotify, request.NotifySource.GetDesc(), 0);
        }

        #endregion
    }
}
