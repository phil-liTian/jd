using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Std;
using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ReturnOrder;
using ShoppingMall.ContractModel.ReturnOrder.Request;
using ShoppingMall.ContractModel.ReturnOrder.Response;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.Service.Repository.Mongo.XiGua;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.Web.Util;
using ShoppingMallService.Business;
using ShoppingMallService.Business.Custom.YOD;
using ShoppingMallService.Business.Model;
using ShoppingMallService.Business.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 退单 相关Service
    /// </summary>
    public class ReturnOrderService
    {
        #region GetInstance
        private static Lazy<ReturnOrderService> _lazy = new Lazy<ReturnOrderService>(() => { return new ReturnOrderService(); });
        public static ReturnOrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ReturnOrderService() { }
        #endregion

        #region 仓储
        /// <summary>
        /// 第三方退款单关联关系表
        /// </summary>
        private Refund3TPMappingRepository refund3TPMappingRep => RepositoryContainer.Resolve<Refund3TPMappingRepository>();

        /// <summary>
        /// 商户地址库
        /// </summary>
        ShopAddressRepository shopAddressRep => RepositoryContainer.Resolve<ShopAddressRepository>();


        /// <summary>
        /// 退款退货时商家收货地址
        /// </summary>
        ReturnAddressRepository returnAddressRep => RepositoryContainer.Resolve<ReturnAddressRepository>();

        /// <summary>
        /// 售后单自动驳回任务
        /// </summary>
        RefundAutoRejectTaskRepository refundAutoRejectTaskRepository => RepositoryContainer.Resolve<RefundAutoRejectTaskRepository>();

        /// <summary>
        /// 优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 交易分账退还仓储
        /// </summary>
        TradeRebateReturnRepository tradeRebateReturnRep => RepositoryContainer.Resolve<TradeRebateReturnRepository>();

        /// <summary>
        /// 交易分账明细仓储
        /// </summary>
        OrderDetailRebateRepository orderDetailRebateRep => RepositoryContainer.Resolve<OrderDetailRebateRepository>();

        /// <summary>
        /// 退款记录表
        /// </summary>
        ReturnOrderRecordRepository returnOrderRecordRep => RepositoryContainer.Resolve<ReturnOrderRecordRepository>();

        /// <summary>
        /// 交易分账仓储
        /// </summary>
        TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();


        AutoIncrementedRepository autoIncrementedRep => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        #endregion

        #region 自动退款服务，一步完成创建支付退单

        /// <summary>
        /// 自动退款服务，一步完成创建支付退单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<AutoRefundModel>> AutoRefund(AutoRefundRequest request)
        {
            return await ReturnOrderBusiness.GetInstance.AutoRefund(request);
        }

        /// <summary>
        /// 批量自动退款服务，一步完成创建支付退单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<AutoRefundBatchResponse>> AutoRefundBatch(AutoRefundBatchRequest request)
        {
            var result = new ResponseModel<AutoRefundBatchResponse>();
            result.Data = new AutoRefundBatchResponse();
            result.Data.IsAllSuccess = true;
            foreach (var item in request.param)
            {
                try
                {
                    var res = await ReturnOrderBusiness.GetInstance.AutoRefund(item);
                    if (res.Code != (int)CodeEnum.Success)
                    {
                        result.Data.IsAllSuccess = false;
                        result.Data.ErrorList.Add(new AutoRefundOrder
                        {
                            MallID = item.MallID,
                            ShopID = item.ShopID,
                            OrderDetailID = item.OrderDetailID,
                            OrderID = item.OrderID
                        });
                    }

                }
                catch (Exception ex)
                {
                    result.Data.IsAllSuccess = false;
                    result.Data.ErrorList.Add(new AutoRefundOrder
                    {
                        MallID = item.MallID,
                        ShopID = item.ShopID,
                        OrderDetailID = item.OrderDetailID,
                        OrderID = item.OrderID
                    });
                }
            }

            return result;
        }

        #endregion

        #region 自动退款任务，由业务接入Hangfire SDK调度
        /// <summary>
        /// 自动退款任务
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<CodeEnum>> AutoRefundTask(string taskId)
        {
            return await ReturnOrderBusiness.GetInstance.AutoRefundTask(taskId);
        }
        #endregion

        #region 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理）任务，由业务接入Hangfire SDK调度
        /// <summary>
        /// 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理）任务，由业务接入Hangfire SDK调度
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public ResponseModel AutoRefundPayTask(string taskId)
        {
            return ReturnOrderBusiness.GetInstance.AutoRefundPayTask(taskId);
        }
        #endregion

        #region 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理）
        /// <summary>
        /// 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AutoRefundPay(AutoRefundPayRequest request)
        {
            return ReturnOrderBusiness.GetInstance.AutoRefundPay(request);
        }
        #endregion


        #region 创建退款单（适用于申请退款动作，不包含退款成功动作），需要签名
        /// <summary>
        /// 创建退款单（适用于申请退款动作，不包含退款成功动作），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<AutoRefundModel>> AddRefundOrder(AutoRefundRequest request)
        {
            return await ReturnOrderBusiness.GetInstance.AddRefundOrder(request);
        }
        #endregion

        #region 驳回退款单（适用于申请退款后的审核驳回），需要签名
        /// <summary>
        /// 驳回退款单（适用于申请退款后的审核驳回），需要签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel RefundOrderReject(RefundOrderRejectRequest request)
        {
            return ReturnOrderBusiness.GetInstance.RefundOrderReject(request);
        }
        #endregion

        #region 售后单自动驳回任务 - 由Hangfire调度

        /// <summary>
        /// 售后单自动驳回任务
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> AutoRejectTask(string taskId)
        {
            return ReturnOrderBusiness.GetInstance.AutoRejectTask(taskId);
        }

        #endregion

        #region 查询退款单信息
        /// <summary>
        /// 批量查询退款单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ReturnOrderSearchResponse> GetReturnOrderBatch(GetReturnOrderBatchRequest request)
        {
            ResponseModel<ReturnOrderSearchResponse> response = new ResponseModel<ReturnOrderSearchResponse>();

            #region 基础参数校验
            if (request == null || request.ReturnOrderIds == null || request.ReturnOrderIds.Count <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "参数异常";
                return response;
            }
            #endregion
            ReturnOrderSearchRequest searchRequest = new ReturnOrderSearchRequest()
            {
                MallID = request.MallID,
                ReturnOrderIds = request.ReturnOrderIds,
                PageIndex = 1,
                PageSize = 100
            };

            response = ReturnOrderBusiness.GetInstance.Search(searchRequest);

            return response;
        }

        #endregion



        #region 退款单审核


        /// <summary>
        /// 退款审核
        /// </summary>
        /// <param name="returnOrderID"></param>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <param name="shopAddressID">退货地址ID</param>
        /// <returns></returns>
        public ResponseModel Approve(EFContext context, long returnOrderID, bool isForce, Tuple<long, string> userTup, long shopAddressID = 0)
        {
            var result = new ResponseModel();
            try
            {
                #region 基础数据获取和校验

                var orderReturn = context.ReturnOrders.Where(r => r.ID == returnOrderID).FirstOrDefault();
                var order = context.Orders.Where(x => x.ID == orderReturn.OrderID).FirstOrDefault();
                if (orderReturn == null)
                {
                    throw new Exception("抱歉，未找到指定退款单;");
                }
                if (orderReturn.ReturnOrderStatus != ReturnOrderStatus.Request)
                {
                    return result;
                }
                if (order == null)
                {
                    throw new Exception("抱歉，未找到对应订单");
                }
                var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == order.OrderTradeID);
                var orderDetails = context.OrderDetails.Where(r => r.SourceOrderDetailID == orderReturn.OrderDetailID &&
                                                                  r.OrderMode == OrderMode.ReplenishOrder &&
                                                                  r.OrderDetailStatus == OrderDetailStatus.Refunding &&
                                                                  r.Status == Mc.Mall.Enum.Status.Normal).ToList();

                if (orderDetails.Count == 0)
                {
                    throw new Exception("没有退款中的商品");
                }

                if (!CheckReturnOrderValid(context, orderReturn, order))
                {
                    throw new Exception("有一笔未处理完成的退单申请");
                }

                #endregion

                #region 京东全球购订单不支持该操作
                if (order.ProductSource3TP == ProductSource3TP.JDWorldwide)
                {
                    result.Code = -1;
                    result.Message = "京东全球购订单不支持退款单审核操作";
                    return result;
                }
                #endregion

                #region 京东售后单审核通过
                if (order.ProductSource3TP == ProductSource3TP.JD)
                {
                    //未确认收获前校验
                    if (order.OrderStatus != OrderStatus.Accomplished)
                    {
                        result.Code = -1;
                        result.Message = "京东商品订单仅支持确认收货后可退款，请驳回";
                        return result;
                    }

                    var refund3tpMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                    #region 校验是否可审核通过

                    foreach (var refund3tpMapping in refund3tpMappings)
                    {
                        JDCPTBusiness.GetInstance.CheckJDRefundOrder(refund3tpMapping, order.UID);
                    }

                    #endregion

                    foreach (var refund3tpMapping in refund3tpMappings)
                    {
                        refund3TPMappingRep.UpdateOne(x => x.ID == refund3tpMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Approve));
                    }

                    orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Approve;
                }

                #endregion

                #region 开普勒售后单审核通过
                if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                {
                    var refund3tpMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);
                    if (refund3tpMappings.Any(x => string.IsNullOrEmpty(x.ServiceID)))
                    {
                        throw new Exception("第三方售后单数据还未准备完全，请稍后重试");
                    }

                    List<int> approveResultList = new List<int>();//审核结果：目前仅支持客户发货
                    foreach (var refund3tpMapping in refund3tpMappings)
                    {
                        var res = JDCPTBusiness.GetInstance.CheckJDCOTRefundOrder(refund3tpMapping, order.MallID);
                        approveResultList.Add(res);
                    }

                    if (approveResultList.Distinct().ToList().Count > 1)
                    {
                        throw new Exception("审核结果存在两种情况，系统暂不支持，请联系管理员");
                    }
                    if (approveResultList.FirstOrDefault() == 33)
                    {
                        //审核结果为客户发货时，需要添加一条ReturnAddress数据
                        JDCPTBusiness.GetInstance.CreateReturnAddress(orderReturn, refund3tpMappings.FirstOrDefault().ServiceID);
                    }

                    foreach (var refund3tpMapping in refund3tpMappings)
                    {
                        //第三方退单 状态已经变更 不需要再去调用接口校验是否审核通过
                        if (refund3tpMapping.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Returned)
                        {
                            continue;
                        }
                        refund3TPMappingRep.UpdateOne(x => x.ID == refund3tpMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Approve));
                    }

                    //开普勒审核通过不作处理，否则会影响用户回寄
                    //如果审核是客户发货，则有通知MQ处理逻辑中自动审核通过
                    orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Approve;
                }

                #endregion

                //曾经新增消费积分的记录，退款时需要退还
                ReturnOrderBusiness.GetInstance.ReturnConsume(isForce, order, orderReturn, orderTrade);

                orderReturn.ReturnOrderStatus = ReturnOrderStatus.Approved;
                orderReturn.CheckReturnTime = DateTime.Now;
                orderReturn.UpdatorID = userTup.Item1;
                orderReturn.Updator = userTup.Item2;
                orderReturn.UpdateTime = DateTime.Now;
                context.Update<ReturnOrder>(orderReturn);

                context.SaveChanges();

                #region 保存退款退货时商家收货地址

                if (shopAddressID > 0)
                {
                    var shopAddress = shopAddressRep.Get(shopAddressID);//退货地址选择，暂不作强校验，因为猫管家还不支持选择地址

                    if (shopAddress != null)
                    {
                        returnAddressRep.InsertByShopAddress(orderReturn, shopAddress);
                    }
                }

                #endregion

                #region 售后单自动驳回任务，仅针对 物流订单 + 售后订单
                if (order.DeliverType == DeliverType.Logistics && orderReturn.ReturnOrderType == ReturnOrderType.ReturnProduct)
                {
                    //仅支持猫酷订单
                    if ((order.ProductSource3TP == ProductSource3TP.MallCoo || order.ProductSource3TP == ProductSource3TP.None))
                    {
                        var refundAutoRejectTask = refundAutoRejectTaskRepository.Get(x => x.ReturnOrderID == orderReturn.ID && x.Status == Status.Normal);

                        if (refundAutoRejectTask == null)
                        {
                            refundAutoRejectTask = new RefundAutoRejectTask()
                            {
                                ReturnOrderID = orderReturn.ID,
                                Reason = "超过用户退回货品时效，您可以重新发起退款申请",
                                AutoRejectTime = DateTime.Now.AddDays(7),//默认七天
                            };

                            refundAutoRejectTaskRepository.Insert(refundAutoRejectTask);
                        }
                        else
                        {
                            refundAutoRejectTaskRepository.UpdateOne(x => x.ID == refundAutoRejectTask.ID, u => u.Set(x => x.AutoRejectTime, DateTime.Now.AddDays(7)));
                        }

                        AutoRejectTask(refundAutoRejectTask.ID);
                    }
                }
                #endregion

                #region 消息推送
                //只针对售后订单
                if (orderReturn.ReturnOrderType == ReturnOrderType.ReturnProduct)
                {
                    ClientMessageTaskBusiness.GetInstance.AddTaskForAfterSaleApprove(order, orderReturn, orderDetails);
                }
                #endregion

            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = $"审核失败：{ex.Message}";
            }
            return result;
        }

        /// <summary>
        /// 验证当前退款单是否是合理的退单
        /// </summary>
        /// <param name="context"></param>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool CheckReturnOrderValid(EFContext context, ReturnOrder orderReturn, Order order)
        {
            var valid = true;
            //抖音订单可以不做校验
            if (order.DataSource == DataSource.TiktokApplet)
            {
                return valid;
            }
            var returnOrderS = new ReturnOrder();
            var validReturnOrders = context.ReturnOrders.Where(x => x.OrderDetailID == orderReturn.OrderDetailID
                                                && x.ID != orderReturn.ID
                                                && x.ReturnOrderStatus != ReturnOrderStatus.Canceled
                                                && x.ReturnOrderStatus != ReturnOrderStatus.Reject
                                                && x.ReturnOrderStatus != ReturnOrderStatus.ReturnFail).OrderByDescending(x => x.ID).ToList();
            if (order.OrderStatus == OrderStatus.Payed || order.OrderStatus == OrderStatus.Accepted || order.OrderStatus == OrderStatus.Send)
            {
                returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnAmount).OrderByDescending(x => x.ID).FirstOrDefault();
            }
            else
            {
                returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnProduct).OrderByDescending(x => x.ID).FirstOrDefault();
            }
            if (returnOrderS != null && returnOrderS.ID > 0)
            {
                valid = false;
            }
            return valid;
        }
        #endregion


        #region 退款 确认退款

        /// <summary>
        /// 确认退款
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Delivered(EFContext context, long returnOrderID, Tuple<long, string> userTup)
        {
            var result = new ResponseModel();


            try
            {
                #region 基础数据获取和校验
                var orderReturn = context.ReturnOrders.Where(r => r.ID == returnOrderID).FirstOrDefault();
                if (orderReturn == null)
                {
                    throw new Exception("抱歉，未找到指定退款单");
                }
                if ((orderReturn.ReturnOrderStatus != ReturnOrderStatus.Approved && orderReturn.ReturnOrderStatus != ReturnOrderStatus.Delivering))
                {
                    return result;
                }
                var order = context.Orders.FirstOrDefault(x => x.ID == orderReturn.OrderID);
                var orderDetails = context.OrderDetails.Where(r => r.SourceOrderDetailID == orderReturn.OrderDetailID &&
                                                                  r.OrderMode == OrderMode.ReplenishOrder &&
                                                                  r.OrderDetailStatus == OrderDetailStatus.Refunding &&
                                                                  r.Status == Mc.Mall.Enum.Status.Normal).ToList();
                var orderDetailOrl = context.OrderDetails.FirstOrDefault(r => r.ID == orderReturn.OrderDetailID);

                if (orderDetails.Count == 0)
                {
                    throw new Exception("没有退款中的商品");
                }

                if (!CheckReturnOrderValid(context, orderReturn, order))
                {
                    throw new Exception("有一笔未处理完成的退单申请");
                }

                var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == order.OrderTradeID);

                if (orderTrade == null)
                {
                    throw new Exception("未找到对应支付单");
                }

                #endregion

                #region 京东订单确认售后
                if (order.ProductSource3TP == ProductSource3TP.JD)
                {
                    var refund3tpMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                    #region 校验是否已经完成

                    foreach (var refund3tpMapping in refund3tpMappings)
                    {
                        JDCPTBusiness.GetInstance.CheckJDRefundOrderForConfirm(refund3tpMapping, order.UID);
                    }
                    #endregion

                    #region 京东订单，确认售后
                    foreach (var refund3tpMapping in refund3tpMappings)
                    {
                        JDCPTBusiness.GetInstance.JDRefundOrderConfirm(refund3tpMapping, order.UID);
                        refund3TPMappingRep.UpdateOne(x => x.ID == refund3tpMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Returned));
                    }

                    orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Returned;

                    #endregion
                }

                #endregion

                #region 开普勒售后单审核通过
                if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                {
                    //未确认收获前校验
                    if (order.OrderStatus != OrderStatus.Accomplished)
                    {
                        throw new Exception("京东商品订单仅支持确认收货后可退款，请驳回");
                    }

                    var refund3tpMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                    var isAllReturned = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Returned);
                    if (isAllReturned == false)
                    {
                        var isAllFailed = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.ReturnFail);
                        if (isAllFailed)
                        {
                            throw new Exception("开普勒售后退款失败，请驳回");
                        }
                        else
                        {
                            throw new Exception("开普勒售后单状态未全部同步，请稍后重试");
                        }
                    }

                    orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Returned;
                }
                #endregion

                #region 判断是否为最后一笔退款

                var isLastReturnOrder = IsAllRefunded(context, orderReturn, order, orderDetails, false);

                #endregion

                #region 昂捷商品退款/退货
                RMISAfterSale(context, order, orderReturn, isLastReturnOrder, orderDetails, orderDetailOrl);
                #endregion

                #region 享库存 售后
                if (order.ProductSource3TP == ProductSource3TP.XKCUN)
                {

                    var refund3tpMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                    var isAllReturned = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Returned);
                    if (isAllReturned == false)
                    {
                        var isAllFailed = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.ReturnFail);
                        if (isAllFailed)
                        {
                            throw new Exception("享库存售后退款失败，请驳回");
                        }
                        else
                        {
                            throw new Exception("享库存售后单状态未全部同步，请稍后重试");
                        }
                    }
                }
                #endregion

                //西瓜券退款
                result = await ReturnOrderBusiness.GetInstance.RefundXGCoupon(order, orderDetailOrl);
                if (result.Code != 1)
                {
                    return result;
                }

                #region 退运费
                //每次确认退款时，需要判断判断是否已经全部退款，如果全部退款的情况下，退运费
                //普通订单未发货时(即没有expressNumber)，如果该订单下所有商品都已退货，则退还运费
                //京东速配订单未发货后：1.如果是被用户拒收了而导致的未发货成功，则不退还运费
                bool isReturnPostFee = false;
                if (isLastReturnOrder && order.DeliverType == DeliverType.Logistics && order.PostFee > 0)
                {
                    if ((order.TransportFormType == TransportFormType.JDSend && order.JDSendStatus != JDSendStatus.Refused && order.JDSendStatus != JDSendStatus.Completed)
                        || (order.TransportFormType != TransportFormType.JDSend && string.IsNullOrEmpty(order.ExpressNumber)))
                    {
                        isReturnPostFee = true;
                        order.BackTotalPrice += order.PostFee;
                        order.BackPostFee += order.PostFee;//加入退运费逻辑
                        orderReturn.ReturnAmount += order.PostFee; //退还运费金额    
                        if (order.PostFeeToBonus.HasValue)//退还运费积分
                        {
                            orderReturn.ReturnBonus += order.PostFeeToBonus.Value;
                        }
                    }
                }
                #endregion

                //享库存的商品跳过了 审核阶段 故需要再确认退款时 退还消费积分
                if (order.ProductSource3TP == ProductSource3TP.XKCUN)
                {
                    //曾经新增消费积分的记录，退款时需要退还
                    ReturnOrderBusiness.GetInstance.ReturnConsume(true, order, orderReturn, orderTrade);
                }

                //防止既创建了退款单，又去走退款流程（注：如果创建退款单的话，则在退款回调里面会走退款流程）
                var haveCashPay = false;
                //创建退款单（如果有进行过现金支付，且本次需要退还现金）
                if (order.PayType != PayType.TiktokPay && order.PayType != PayType.NoSelect && order.OrderPayStatus == OrderPayStatus.Payed && orderReturn.ReturnAmount > 0)
                {
                    haveCashPay = true;
                    CreateRefund(context, order, orderReturn, orderTrade, userTup, orderDetails.FirstOrDefault().BackQuantity, orderDetailOrl.BackQuantity, orderDetailOrl.Quantity, isReturnPostFee);
                }

                orderReturn.ReturnOrderStatus = ReturnOrderStatus.WaitReturn;

                #region 为了防止并发，检查updateTime时间是否一致

                var orderCheck = context.Orders.FirstOrDefault(x => x.ID == orderReturn.OrderID);

                if (orderCheck.UpdateTime == order.UpdateTime)
                {
                    order.UpdateTime = DateTime.Now;
                    order.UpdatorID = userTup.Item1;
                    order.Updator = userTup.Item2;
                    context.Update<Order>(order);
                    orderReturn.UpdatorID = userTup.Item1;
                    orderReturn.Updator = userTup.Item2;
                    orderReturn.UpdateTime = DateTime.Now;
                    context.Update<ReturnOrder>(orderReturn);
                }
                else
                {
                    throw new Exception("当前订单正在处理，请稍后");
                }

                #endregion

                foreach (var orderDetail in orderDetails)
                {
                    orderDetail.OrderDetailStatus = OrderDetailStatus.RefundAudited;
                    orderDetail.Updator = userTup.Item2;
                    orderDetail.UpdatorID = userTup.Item1;
                    orderDetail.UpdateTime = DateTime.Now;
                    context.Update<OrderDetail>(orderDetail);
                }
                context.SaveChanges();

                /**
                 *  如果仅用了积分支付，则在审核通过时，直接走退款成功流程，否则走创建退款单流程（废弃：因为已发货的订单是不退运费的）
                 *  只要没有走“申请退款单”流程，则一定会走“审核通过退款”的流程（表示只退积分、不退金额）
                 *  抖音走回调通知
                 */
                if (!haveCashPay && order.PayType != PayType.TiktokPay)
                {
                    var request = new RefundNotifyRequest()
                    {
                        RefundNo = orderReturn.RefundNo,
                        RefundTime = DateTime.Now,
                        Timestamp = DateTime.UtcNow.ToString(),
                        Success = true
                    };

                    var response = ReturnOrderBusiness.GetInstance.RefundCallBack(request, "", false, false);
                    if (response.Code != (int)CodeEnum.Success)
                    {
                        throw new Exception(response.Message);
                    }

                    // 退款成功更新优惠明细的 OrderTime值
                    orderPromotionDetailRep.UpdateOne(x => x.ReturnOrderID == orderReturn.ID && x.Type == OrderPromotionDetailType.OrderBack, x => x.Set(t => t.OrderTime, DateTime.Now));
                }

                #region 确认退款推送消息
                ClientMessageTaskBusiness.GetInstance.AddTaskForRefundApprove(order, orderReturn, orderDetails);
                #endregion


            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = $"审核失败：{ex.Message}";
            }
            return result;
        }



        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="orderTrade"></param>
        /// <param name="backQuantity"></param>
        /// <param name="backTotalQuantiy"></param>
        /// <param name="quantity"></param>
        /// <param name="isReturnPostFee"></param>
        private void CreateRefund(EFContext context, Order order, ReturnOrder orderReturn, OrderTrade orderTrade, Tuple<long, string> userTup, int backQuantity = 0, int backTotalQuantiy = 0, int quantity = 0, bool isReturnPostFee = false)
        {
            var initRebateRefundDataRes = InitRebateRefundData(context, order, orderReturn, orderTrade, backQuantity, backTotalQuantiy, quantity, isReturnPostFee, userTup);
            List<NewRefundRequest> newRefundRequests = new List<NewRefundRequest>();
            foreach (var item in initRebateRefundDataRes.Data.Item1)
            {
                var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(item);
                if (refundResponse.Code != (int)CodeEnum.Success)
                {
                    throw new Exception(refundResponse.Message);
                }
                newRefundRequests.Add(item);
            }
            //创建退款退款生成的退款单记录
            AddReturnOrderRetry(order.MallID, order.ShopID, orderReturn.ID, newRefundRequests, userTup);

            if (initRebateRefundDataRes.Code == 1)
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


        /// <summary>
        /// 初始化退款时 分账退还记录，状态为Apply, 需要等退款回调通知时，才从TradeRebate中减掉退还金额
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnAmount"></param>
        /// <param name="isReturnPostFee"></param>
        /// <param name="refundRequest"></param>
        /// <returns></returns>
        private ResponseModel<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>> InitRebateRefundData(EFContext context, Order order, ReturnOrder returnOrder, OrderTrade orderTrade, int backQuantity, int backTotalQuantiy, int quantity, bool isReturnPostFee, Tuple<long, string> userTup)
        {
            ResponseModel<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>> res = new ResponseModel<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>>();

            List<NewRefundRequest> NewRefundRequestList = new List<NewRefundRequest>();
            List<TradeRebateReturn> TradeRebateReturnList = new List<TradeRebateReturn>();
            List<OrderDetailRebate> OrderDetailRebateList = new List<OrderDetailRebate>();

            var isCombinePay = orderTrade.IsCombinePay;//是否合单支付的

            var returnAmountTotal = returnOrder.ReturnAmount;
            var returnedJDSendPostFee = order.TransportFormType == TransportFormType.JDSend && isReturnPostFee ? order.PostFee : 0;//退还的京东速配运费
            var returnedShopPostFee = order.TransportFormType != TransportFormType.JDSend && isReturnPostFee ? order.PostFee : 0;//退还的普通运费

            var refundRequest = new NewRefundRequest()
            {
                RefundNo = returnOrder.RefundNo,
                OrderNo = isCombinePay ? order.TradeRebateNo : order.OrderTradeNo,//如果是合单支付，那么这里应该取合单支付的单号
                Amount = isCombinePay ? returnAmountTotal - returnedJDSendPostFee : returnAmountTotal,//如果是合单支付，京东速配运费需要单独退
                OperatorUserId = userTup.Item1,
                OperatorName = userTup.Item2,
                RefundDes = returnOrder.ReturnReason
            };

            //退款金额必须大于0
            if (refundRequest.Amount > 0)
            {
                NewRefundRequestList.Add(refundRequest);
            }

            #region 基础数据校验
            if (order.OrderType == OrderType.Custom || order.OrderType == OrderType.CustomCreation)
            {
                NewRefundRequestList = CustomRefundData(context, orderTrade, returnOrder, backQuantity, quantity, backTotalQuantiy, userTup);
                if (NewRefundRequestList.Count == 0)
                {
                    NewRefundRequestList.Add(refundRequest);
                }
                res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);
                return res;
            }

            var tradeRebate = tradeRebateRep.Get(x => x.TradeRebateNo == order.TradeRebateNo && x.TradeRebateType == TradeRebateType.Shop);
            if (tradeRebate == null)
            {
                res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);
                return res;
            }

            #endregion

            #region 合单时，保存一条TradeRebateReturn合单退还数据

            var TRReturnNo = autoIncrementedRep.GetTRReturnNo(order.MallID, order.ShopID);
            refundRequest.SharingReturnNo = TRReturnNo;

            #region 计算补差回退金额

            var orderPromotionDetails = orderPromotionDetailRep.Get(x => x.ReturnOrderID == returnOrder.ID && x.Type == OrderPromotionDetailType.OrderBack);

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

                var oDRebateList = orderDetailRebateRep.GetList(x => x.OrderDetailID == returnOrder.OrderDetailID && x.RebateRecordType == RebateRecordType.Rebate);
                var ODRebateMain = oDRebateList.FirstOrDefault(x => x.IsMainAccount);

                var oDRebateReturnList = orderDetailRebateRep.GetList(x => x.OrderDetailID == returnOrder.OrderDetailID && x.RebateRecordType == RebateRecordType.RebateReturn);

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
            var tradeRebate_JDPostFee = tradeRebateRep.Get(x => x.OrderTradeID == order.OrderTradeID && x.TradeRebateType == TradeRebateType.JDSendPostFee);

            if (returnedJDSendPostFee > 0)
            {
                var newRefndNo = autoIncrementedRep.GetRefundNo(returnOrder.MallID);
                var newTRReturnNo = autoIncrementedRep.GetTRReturnNo(order.MallID, order.ShopID);

                #region 生成一条新的退款支付请求

                var refundRequest_JDPostFee = new NewRefundRequest()
                {
                    RefundNo = newRefndNo,
                    OrderNo = tradeRebate_JDPostFee.TradeRebateNo,//京东速配运费退还时，应该从支付时对应的收款账号
                    Amount = returnedJDSendPostFee,
                    OperatorUserId = 0,
                    OperatorName = "service",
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


        private List<NewRefundRequest> CustomRefundData(EFContext context, OrderTrade orderTrade, ReturnOrder returnOrder, int backQuantity, int quantity, int backTotalQuantiy, Tuple<long, string> userTup)
        {
            List<NewRefundRequest> requests = new List<NewRefundRequest>();
            var subAccounts = drpSubAccountRep.GetList(x => x.OrderTradeID == orderTrade.ID);

            var orderDetail = context.OrderDetails.FirstOrDefault(x => x.ID == returnOrder.OrderDetailID);
            var drpOrderItems = context.DrpOrderItem.Where(x => x.RefOrderID == orderDetail.OrderID && x.RefOrderItemID == orderDetail.ID).ToList();
            var orderItemIds = drpOrderItems.Select(x => x.ID).ToList();
            var allDrpCharges = context.DrpCharge.Where(x => orderItemIds.Contains(x.OrderItemID)).ToList();
            var drpCharges = allDrpCharges.Where(x => x.Side == DrpFinanceType.Income).ToList();
            var refund_DrpCharges = allDrpCharges.Where(x => x.Side != DrpFinanceType.Income).ToList();
            List<DrpCharge> drpChargeTemp = new List<DrpCharge>();
            int tempBackQuantity = backQuantity;
            decimal tempBackPrice = 0;
            decimal serviceFee = 0;
            decimal returnAmount = 0;
            if (backTotalQuantiy == quantity)
            {
                serviceFee = drpCharges.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side == DrpFinanceType.Income).Sum(x => x.Amount) - drpCharges.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side != DrpFinanceType.Income).Sum(x => x.Amount);
                returnAmount = returnOrder.ReturnAmount - serviceFee;
            }
            else
            {
                serviceFee = drpCharges.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side == DrpFinanceType.Income).Sum(x => x.Amount);
                returnAmount = returnOrder.ReturnAmount - Math.Floor(backQuantity * serviceFee * 100 / quantity) / 100M;
            }

            var drpOrder = context.DrpOrder.FirstOrDefault(x => x.TradeID == orderTrade.ID);
            foreach (var item in drpOrderItems)
            {

                if (tempBackQuantity == 0) { break; }
                if (item.Quantity - item.ReturnQuantity == 0) { continue; }
                decimal _returnAmount = item.Amount - item.ReturnAmount;
                if (_returnAmount > returnAmount)
                {
                    _returnAmount = returnAmount;
                }
                returnAmount -= _returnAmount;
                var drpChargeList = drpCharges.Where(x => x.OrderItemID == item.ID).ToList();
                var refundDrpChargesList = refund_DrpCharges.Where(x => x.OrderItemID == item.ID).ToList();
                if (item.Quantity - item.ReturnQuantity >= tempBackQuantity)
                {
                    drpChargeTemp.AddRange(DrpOrderBusiness.GetInstance.GetChargeData(drpChargeList, refundDrpChargesList, item, tempBackQuantity, _returnAmount, returnOrder.ReturnOrderType, drpOrder));
                    break;
                }

                tempBackQuantity -= (item.Quantity - item.ReturnQuantity);
                decimal backPrice = _returnAmount;
                if (tempBackQuantity == 0) { backPrice = _returnAmount - tempBackPrice; }
                tempBackPrice += backPrice;
                drpChargeTemp.AddRange(DrpOrderBusiness.GetInstance.GetChargeData(drpChargeList, refundDrpChargesList, item, item.Quantity - item.ReturnQuantity, backPrice, returnOrder.ReturnOrderType, drpOrder));
            }


            var gp = (from a in drpChargeTemp
                      group a by a.ShopID into pp
                      select new
                      {
                          shopId = pp.Key,
                          amount = pp.Sum(x => x.Amount)
                      }).ToList();
            foreach (var item in gp)
            {
                var dprSubAccount = subAccounts.FirstOrDefault(x => x.ShopID == item.shopId);
                if (dprSubAccount == null)
                {
                    continue;
                }
                requests.Add(new NewRefundRequest
                {
                    RefundNo = returnOrder.RefundNo,
                    OrderNo = dprSubAccount.TradeRebateNo,//如果是合单支付，那么这里应该取合单支付的单号
                    Amount = item.amount,//如果是合单支付，京东速配运费需要单独退
                    OperatorUserId = userTup.Item1,
                    OperatorName = userTup.Item2,
                    RefundDes = returnOrder.ReturnReason
                });
            }
            return requests;
        }

        /// <summary>
        /// 添加退款记录
        /// </summary>
        private void AddReturnOrderRetry(long mallId, long shopId, long returnOrderId, List<NewRefundRequest> requests, Tuple<long, string> userTup)
        {
            List<ReturnOrderRecord> records = new List<ReturnOrderRecord>();
            foreach (var request in requests)
            {
                var returnOrderRetry = new ReturnOrderRecord();
                returnOrderRetry.MallId = mallId;
                returnOrderRetry.ShoppId = shopId;
                returnOrderRetry.ReturnNo = request.RefundNo;
                returnOrderRetry.ReturnOrderId = returnOrderId;
                returnOrderRetry.SharingReturnNo = request.SharingReturnNo;
                returnOrderRetry.SubsidyReturnNo = request.SubsidyReturnEntity?.SubsidyReturnNo ?? "";
                returnOrderRetry.ReqJson = JsonConvert.SerializeObject(request);
                returnOrderRetry.Creator = userTup.Item2;
                returnOrderRetry.CreatorId = userTup.Item1;
                records.Add(returnOrderRetry);
            }
            if (records.Count > 0)
            {
                returnOrderRecordRep.InsertBatch(records);
            }
        }


        /// <summary>
        /// 昂捷售后
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="isLastReturnOrder"></param>
        private void RMISAfterSale(EFContext context, Order order, ReturnOrder orderReturn, bool isLastReturnOrder, List<OrderDetail> orderDetails, OrderDetail orderDetailOrl)
        {
            if (order.ProductSource3TP != ProductSource3TP.RMIS)
            {
                return;
            }
            var orderDetailExpands = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
            //售后退货
            if (orderReturn.ReturnOrderType == ReturnOrderType.ReturnProduct)
            {
                RMISBusiness.GetInstance.RMISReturn(order, orderReturn, orderDetails, orderDetailExpands);

            }
            //未发货前退款
            else
            {
                //昂捷自提订单 如已发货 需要走售后流程
                if (order.DeliverType == DeliverType.StorePickup && order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Send)
                {
                    RMISBusiness.GetInstance.RMISReturn(order, orderReturn, orderDetails, orderDetailExpands);
                }
                else
                {
                    RMISBusiness.GetInstance.RMISRefund(context, order, orderDetailOrl, isLastReturnOrder);
                }
            }

        }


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
        #endregion


        #region 支持用户申请退款后，自动审核、自动确认退款

        /// <summary>
        /// 申请退款后，自动审核、自动确认退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AutoApproveAndDelivered(AutoApproveAndDeliveredRequest request)
        {
            var result = new ResponseModel();
            Tuple<long, string> userTup = new Tuple<long, string>(0, "任务自动审核退款");
            if (request.OrderReturnID == 0)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var locked = rep_Redis.LockeTake(request.OrderReturnID.ToString(), "OrderReturn");
            if (!locked)
            {
                result.Code = -1;
                result.Message = "正在处理，请稍后";
                return result;
            }
            using (EFContext context = new EFContext())
            {
                var approveRes = Approve(context, request.OrderReturnID, true, userTup, 0);
                if (approveRes.Code != 1)
                {
                    rep_Redis.LockRelease(request.OrderReturnID.ToString(), "OrderReturn");
                    return approveRes;
                }
                result = await Delivered(context, request.OrderReturnID, userTup);
                rep_Redis.LockRelease(request.OrderReturnID.ToString(), "OrderReturn");
                return result;
            }
        }

        #endregion



    }
}
