package com.jd.mallcoo.tuan.task.core.service;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.mq.MqConstant;
import com.jd.mallcoo.tuan.common.mq.MqSendService;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.task.TaskRunInfo;
import com.jd.mallcoo.tuan.common.utils.IdBuilderUtil;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.common.utils.VersionUtil;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import com.jd.mallcoo.tuan.service.contract.dto.TuanRefundInfoItem;
import com.jd.mallcoo.tuan.task.core.client.PayCenterApiClient;
import com.jd.mallcoo.tuan.task.core.client.UserApiClient;
import com.jd.mallcoo.tuan.task.core.client.dto.AsyncSharingDataExtend;
import com.jd.mallcoo.tuan.task.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.task.core.client.dto.SharePaymentOrderResponse;
import com.jd.mallcoo.tuan.task.core.client.dto.SharingData;
import com.jd.mallcoo.tuan.task.core.client.request.*;
import com.jd.mallcoo.tuan.task.core.client.response.BonusPostCModel;
import com.jd.mallcoo.tuan.task.core.client.response.RefundResponse;
import com.jd.mallcoo.tuan.task.core.repository.mongo.*;
import com.jd.mallcoo.tuan.task.core.repository.mysql.*;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

@Service
public class OrderRefundService {

    private static final Logger log = LoggerFactory.getLogger(OrderRefundService.class);

    @Autowired
    private RefundOrderRepository refundOrderRepository;
    @Autowired
    private RefundOrderItemRepository refundOrderItemRepository;
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private PayCenterApiClient payCenterApiClient;
    @Autowired
    private OrderTransService orderTransService;
    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private OrderCommonService orderCommonService;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private OrderGoodsInfoRepository goodsRep;
    @Autowired
    private UserApiClient userApiClient;
    @Autowired
    private MqSendService mqSendService;
    @Autowired
    private TuanRefundMQRecordRepository tuanRefundMQRecordRepository;
    @Autowired
    private TuanService tuanService;
    @Autowired
    private TuanShareDetailRepository tuanShareDetailRepository;
    @Autowired
    private TuanShareOrderRepository tuanShareOrderRepository;

    public boolean onUnFreezeCouponTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return freezeCouponFailed(false, message);
        } else {
            return runFreezeCouponTask(false, message);
        }
    }

    public boolean onFreezeCouponTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return freezeCouponFailed(true, message);
        } else {
            return runFreezeCouponTask(true, message);
        }
    }

    public boolean onSystemRefundTask(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        String orderId = message.getInfoId();
        String refundReason = (String) message.getContext().get("refundReason");
        int channel = 0;
        Object c;
        if (message.getContext().containsKey("channel") && (c = message.getContext().get("channel")) != null) {
            int v;
            try {
                v = Integer.parseInt(c.toString());
                channel = v;
            } catch (NumberFormatException e) {
                // ignore
            }
        }
        log.info("OnSystemRefundTask, orderId:{}, refundReason:{}, channel:{}", orderId, refundReason, channel);
        Order order = orderRepository.getOrder(orderId);
        if (order == null) {
            return true;
        }
        String resourceId = "sysrefund_" + orderId;
        int expire = 500;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return false;
            }
            var res = applySystemRefundOrder(order, refundReason, channel);
            return res.getCode() == CodeEnum.SUCCESS.getCode();
        } catch (Exception ex) {
            log.error("", ex);
            return false;
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    public boolean onCouponExpiredRefundTask(TaskRunInfo message) {
        String orderItemId = message.getInfoId();
        OrderItem orderItem = orderItemRepository.getOrderItem(orderItemId);
        long couponId = (Long) message.getContext().get("couponid");
        String resourceId = "sysrefund_couponexpire_" + orderItem.getOrderId();
        int expire = 500;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return false;
            }
            RefundOrderItem existedRefundOrderItem = refundOrderItemRepository.getRefundOrderItemByOrderItemId(orderItemId);
            if (existedRefundOrderItem != null) {
                Integer[] allowRefundStatus = {OrderRefundStatus.AuditFail.getCode(), OrderRefundStatus.None.getCode(),
                        OrderRefundStatus.RefundFailed.getCode(), OrderRefundStatus.AuditSuccess.getCode()};
                if (!Arrays.asList(allowRefundStatus).contains(orderItem.getRefundStatus())) {
                    return true;
                }
            }
            if (orderItem.getRefundStatus() == OrderRefundStatus.Auditing.getCode()) {
                return true;
            }
            RefundOrder refundOrder = null;
            if (orderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() && !StringUtils.isEmpty(orderItem.getRefundOrderId())) {
                refundOrder = refundOrderRepository.getRefundOrder(orderItem.getRefundOrderId());
            }
            if (refundOrder != null && refundOrder.getCash().compareTo(BigDecimal.ZERO) > 0) {
                var res1 = createPayCenterRefundOrder(refundOrder);
                if (res1.getCode() == 1) {
                    return true;
                }
                log.error("create paycenter refundorder failed.code:{},msg:{}", res1.getCode(), res1.getMessage());
                throw new RuntimeException("create paycenter refundorder failed:" + res1.getMessage());
            }
            Order order = orderRepository.getOrder(orderItem.getOrderId());
            if (order == null) {
                return true;
            }
            var orderItemList = orderItemRepository.getOrderItemsByOrderId(orderItem.getOrderId());
            if (orderItemList == null || orderItemList.isEmpty()) {
                return true;
            }
            var orderItemIds = orderItemList.stream().map(OrderItem::getId).collect(Collectors.toList());
            var orderGoodsList = goodsRep.getGoodsInfosByOrderItemIds(orderItemIds);
            var coupons = orderGoodsList.stream().filter(c -> c.getOrderItemId().equals(orderItemId) && c.getCouponId() != 0).toList();
            if (coupons.isEmpty()) {
                return true;
            }
            var expireOrderItemList = new ArrayList<OrderItem>();
            var orginCoupons = coupon2Service.getCouponList(orderItem.getMallId(), orderItem.getUserId(), orderItemList.stream().map(OrderItem::getId).collect(Collectors.toList()));
            if (orginCoupons == null) {
                return false;
            }
            var refundItemList = refundOrderItemRepository.getRefundOrderItemsByOrderItemIds(new ArrayList<>(orginCoupons.keySet()));
            for (Map.Entry<String, List<GetCouponListByBusinessIDsOut>> orginCouponsItem : orginCoupons.entrySet()) {
                boolean refundAble = orginCouponsItem.getValue().stream().allMatch(c -> c.getUseState() == UseCouponState.Expire.getCode() && c.getState() == 3);
                if (refundAble) {
                    RefundOrderItem refundOrderItem = refundItemList.stream().filter(a -> a.getOrderItemId().equals(orginCouponsItem.getKey())).findFirst().orElse(null);
                    OrderItem existOrderItem = orderItemList.stream().filter(a -> a.getId().equals(orginCouponsItem.getKey())).findFirst().orElse(null);
                    if (existOrderItem != null) {
                        var itemGoodsList = orderGoodsList.stream().filter(c -> c.getOrderItemId().equals(orginCouponsItem.getKey())).toList();
                        if (!itemGoodsList.isEmpty() && itemGoodsList.size() == orginCouponsItem.getValue().size()) {
                            if (refundOrderItem == null) {
                                expireOrderItemList.add(existOrderItem);
                            } else {
                                if (existOrderItem.getRefundStatus() == OrderRefundStatus.AuditFail.getCode() || existOrderItem.getRefundStatus() == OrderRefundStatus.None.getCode() || existOrderItem.getRefundStatus() == OrderRefundStatus.RefundFailed.getCode()) {
                                    expireOrderItemList.add(existOrderItem);
                                }
                            }
                        }
                    }
                }
            }
            if (expireOrderItemList.isEmpty()) {
                return true;
            }
            refundOrder = new RefundOrder();
            refundOrder.setRefundType(OrderRefundType.System.getCode());
            refundOrder.setApplyTime(LocalDateTime.now());
            refundOrder.setRefundTarget(OrderRefundTarget.PayChannel.getCode());
            refundOrder.setRefundReason("团购券过期，自动退款");
            refundOrder.populateOrderInfo(order);
            refundOrder.setCash(expireOrderItemList.stream()
                    .map(OrderItem::getItemCash)
                    .reduce(BigDecimal.ZERO, BigDecimal::add));
            if (refundOrder.getCash().compareTo(BigDecimal.ZERO) > 0) {
                refundOrder.setRefundFlow(order.isPayOrderCreated() ? OrderRefundFlow.PayCenter.getCode() : OrderRefundFlow.TuanManual.getCode());
            } else {
                refundOrder.setRefundFlow(OrderRefundFlow.FullScore.getCode());
            }
            int refundOrderStatus;
            if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                refundOrderStatus = OrderRefundStatus.Refunded.getCode();
            } else {
                refundOrderStatus = OrderRefundStatus.AuditSuccess.getCode();
            }
            refundOrder.setRefundStatus(refundOrderStatus);
            String refundOrderId = IdBuilderUtil.createRefundOrderId(refundOrder.getId(), refundOrder.getUserId());
            refundOrder.setId(refundOrderId);
            List<RefundOrderItem> refundOrderItemList = new ArrayList<>();
            List<OrderItemLog> orderItemLogList = new ArrayList<>();
            List<OrderItem> updateOrderItemList = new ArrayList<>();
            for (String orderItemID : expireOrderItemList.stream().map(OrderItem::getId).toList()) {
                RefundOrderItem refundOrderItem = new RefundOrderItem();
                refundOrderItem.setOrderItemId(orderItemID);
                refundOrderItem.setRefundOrderId(refundOrderId);
                refundOrderItem.setMallId(order.getMallId());
                refundOrderItemList.add(refundOrderItem);
                OrderItem updateOrderItem = orderItemList.stream().filter(x -> x.getId().equals(orderItemID)).findFirst().orElse(null);
                if (updateOrderItem != null) {
                    OrderItemLog orderItemLog = new OrderItemLog();
                    orderItemLog.setOrderId(order.getId());
                    orderItemLog.setOrderItemId(orderItemID);
                    orderItemLog.setOldRefundOrderId(updateOrderItem.getRefundOrderId());
                    orderItemLog.setNewRefundOrderId(refundOrderId);
                    orderItemLog.setOldRefundStatus(updateOrderItem.getRefundStatus());
                    orderItemLog.setNewRefundStatus(refundOrderStatus);
                    orderItemLog.setVersion(updateOrderItem.getVersion() + 1);
                    orderItemLogList.add(orderItemLog);
                    updateOrderItem.setRefundOrderId(refundOrderId);
                    updateOrderItem.setRefundStatus(refundOrderStatus);
                    updateOrderItemList.add(updateOrderItem);
                    refundOrder.setScore(refundOrder.getScore().add(updateOrderItem.getItemScore()));
                }
            }
            refundOrder.setScoreRefundStatus(refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 ? OrderResourceStatus.Returning.getCode() : OrderResourceStatus.None.getCode());
            boolean insertSuccess = insertRefundOrder(refundOrder, refundOrderItemList, updateOrderItemList, orderItemLogList);
            if (!insertSuccess) {
                return false;
            }
            ResponseModel<RefundOrder> res = new ResponseModel<>();
            res.setCode(-1);
            if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                addReturnScoreTask(refundOrderId);
            }
            if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
                res = createPayCenterRefundOrder(refundOrder);
                if (res.getCode() == 1) {
                    return true;
                }
                log.error("create paycenter refundorder failed.code:{},msg:{}", res.getCode(), res.getMessage());
                throw new RuntimeException("create paycenter refundorder failed:" + res.getMessage());
            } else {
                return true;
            }
        } catch (Exception ex) {
            log.error("", ex);
            return false;
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 冻结卡券
     */
    public boolean onRefundFreezeCouponTask(TaskRunInfo message) {
        log.info("进入冻结卡券");
        List<OrderItem> selectedRefundOrderItemList = new ArrayList<>();
        String mallIdStr = message.getContext().get("mallId").toString();
        String userIdStr = message.getContext().get("userId").toString();
        String refundNumStr = message.getContext().get("refundNum").toString();
        String refundReason = message.getContext().get("refundReason").toString();
        String refundOrderId = message.getContext().get("refundOrderId").toString();
        String orderId = message.getInfoId();
        try {
            long mallId = Long.parseLong(mallIdStr);
            long userId = Long.parseLong(userIdStr);
            int refundNum = Integer.parseInt(refundNumStr);

            // 参数校验
            if (mallId <= 0 || userId <= 0 || StringUtils.isEmpty(orderId) || StringUtils.isEmpty(refundOrderId) || refundNum <= 0 || StringUtils.isBlank(refundReason) || refundReason.length() > 200) {
                return false;
            }

            // 订单校验
            Order order = orderRepository.getOrder(orderId);
            if (order == null || order.getOrderStatus() != OrderStatus.Payed.getCode() || order.getUserId() != userId || order.getMallId() != mallId) {
                return false;
            }
            if (order.getRefundAvailableTime() != null && order.getRefundAvailableTime().isAfter(LocalDateTime.now())) {
                return false;
            }

            String resourceId = "refundfreezecoupon_" + refundOrderId;
            int expire = 1000;
            RLock lock = redissonClient.getLock(resourceId);
            try {
                if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                    return false;
                }
                return doRefundOrderFreezeCoupon(order, refundOrderId, message.isExpire(), refundNum);
            } catch (Exception ex) {
                log.error("", ex);
                return false;
            } finally {
                if (lock.isHeldByCurrentThread()) {
                    lock.unlock();
                }
            }
        } catch (Exception ex) {
            log.error("CreateRefundOrderAsync exception, mallId:{}, userId:{}, orderId:{}, orderItemId:{}, refundReason:{} {}",
                    mallIdStr, userIdStr, orderId,
                    selectedRefundOrderItemList.stream().map(OrderItem::getId).collect(Collectors.joining(",")),
                    refundReason, ex);
            return false;
        }
    }

    /**
     * 退还积分
     */
    public boolean onReturnScoreTask(TaskRunInfo message) {
        RefundOrder refundOrder = refundOrderRepository.getRefundOrder(message.getInfoId());

        if (refundOrder == null || refundOrder.getScore().compareTo(BigDecimal.ZERO) <= 0 || refundOrder.getScoreRefundStatus() == OrderResourceStatus.Returned.getCode()) {
            return true;
        }
        if (message.isExpire()) {
            return returnScoreFailed(refundOrder);
        } else {
            return runReturnScoreTask(refundOrder);
        }
    }

    /**
     订单项卡券发放状态查询任务
     */
    public boolean onOrderSendCouponStatusTask(TaskRunInfo message) {
        Order order = orderRepository.getOrder(message.getInfoId());
        if (order == null) {
            return false;
        }
        if (order.getSendCouponStatus() == SendCouponStatus.Success.getCode() || order.getOrderStatus() != OrderStatus.Payed.getCode()) {
            return true;
        }

        var orderItems = orderItemRepository.getOrderItemsByOrderId(message.getInfoId());
        if (orderItems == null || orderItems.isEmpty()) {
            return false;
        }

        var orderItemIds = orderItems.stream().map(OrderItem::getId).collect(Collectors.toList());
        var orderGoodsInfoList = orderCommonService.getOrderGoodsInfosByOrderItemIds(orderItemIds);
        if (orderGoodsInfoList == null || orderGoodsInfoList.isEmpty()) {
            return false;
        }

        var deliveringOrderItems = orderItems.stream().filter(g -> g.getOrderStatus() == OrderStatus.Delivering.getCode()).toList();


        if (!deliveringOrderItems.isEmpty()) {
            order.setSendCouponStatus(SendCouponStatus.Delivering.getCode());
            VersionUtil.updateVersion(order);
            return orderRepository.updateById(order);

        } else {
            Integer[] waitDeliveryOrderStatusList = new Integer[]{OrderStatus.Payed.getCode(), OrderStatus.WaitDelivery.getCode()};
            var toDeliveryOrderItems = orderItems.stream().filter(g -> List.of(waitDeliveryOrderStatusList).contains(g.getOrderStatus())).toList();
            int waitDeliveryNum = toDeliveryOrderItems.size();
            if (waitDeliveryNum > 0) {
                return false;
            }


            var orderExtend = orderCommonService.getOrderExtend(order.getId());
            var deliverySuccessOrderGoods = orderGoodsInfoList.stream().filter(p -> p.getCouponId() > 0).toList();
            if (!deliverySuccessOrderGoods.isEmpty()) {
                if (deliverySuccessOrderGoods.size() == orderGoodsInfoList.size()) {
                    order.setSendCouponStatus(SendCouponStatus.Success.getCode());
                } else {
                    order.setSendCouponStatus(SendCouponStatus.Partial.getCode());
                }

                if (orderExtend.getEnableShareProfit()) {
                    orderCommonService.updateOrderExtendShareStatus(order.getId(), TuanShareStatus.Waiting.getCode());
                }
            } else {
                order.setSendCouponStatus(SendCouponStatus.Fail.getCode());
            }

            List<OrderItem> deliveryFailOrderItems = orderItems.stream().filter(g -> g.getOrderStatus() == OrderStatus.DeliveryFailed.getCode() && (StringUtils.isEmpty(g.getRefundOrderId()))).collect(Collectors.toList());
            try {
                if (!deliveryFailOrderItems.isEmpty()) {
                    String resourceId = "sendCouponFailedAutoRefund_" + order.getId();
                    int expire = 1000;
                    RLock lock = redissonClient.getLock(resourceId);
                    try {
                        if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                            return false;
                        }

                        var doResult = doSendCouponFailedAutoRefund(order, deliveryFailOrderItems, orderItemIds);
                        return doResult.getCode() == CodeEnum.SUCCESS.getCode();
                    } finally {
                        if (lock.isHeldByCurrentThread()) {
                            lock.unlock();
                        }
                    }
                } else {
                    VersionUtil.updateVersion(order);
                    return orderRepository.updateById(order);
                }
            } catch (Exception ex) {
                log.error("订单{}发券状态查询任务执行异常:{}", order.getId(), ex);
                return false;
            }

        }
    }

    /**
     * 分账明细券使用状态查询任务
     */
    public boolean onShareDetailCouponStatusTask(TaskRunInfo message) {
        if (message.getRetryCount() > 5)
            return true;

        // 获取订单号
        String orderId = message.getContext().get("orderid").toString();

        int code = doQueryShareDetailCouponStatusProcess(orderId);
        return code == CodeEnum.SUCCESS.getCode();
    }

    /**
     * 卡券过期订单分账任务
     */
    public boolean onOrderShareRefundHandleTask(TaskRunInfo message) {
        if (message.isExpire())
            return true;

        String orderId = message.getContext().get("orderid").toString();
        int code = doOrderShareRefundHandle(orderId);
        log.info("卡券过期订单分账任务:{}", code);
        return code == CodeEnum.SUCCESS.getCode();
    }


    /**
     * 处理卡券过期订单分账业务
     */
    public int doOrderShareRefundHandle(String orderId) {
        log.info("进入卡券过期订单分账业务");
        Order order = orderRepository.getOrder(orderId);
        if (order == null)
            return CodeEnum.OrderNotFound.getCode();
        // 获取全部订单项
        List<OrderItem> orderItems = orderCommonService.getOrderItemsByOrderId(orderId);
        if (orderItems == null || orderItems.isEmpty())
            return CodeEnum.OrderItemNotFound.getCode();

        OrderExtend orderExtend = orderCommonService.getOrderExtend(orderId);

        if (orderExtend == null)
            return CodeEnum.OrderNotFound.getCode();

        // 资源Id
        String resourceId = String.format("sharerefund_%s", order.getId());
        int lockExpire = 1000;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }
            boolean isAllFinalState = true;
            // 获取券分账明细
            List<TuanShareDetail> shareDetailList = tuanShareDetailRepository.getListByTuanOrderId(order.getMallId(), order.getId(), false);

            List<TuanShareDetail> notFinalStateShareDetailList = shareDetailList.stream().filter(p -> p.getShareStatus() == TuanShareStatus.Waiting.getCode() || p.getShareStatus() == TuanShareStatus.CreateFailed.getCode()).toList();
            if (!notFinalStateShareDetailList.isEmpty()) {
                // 如果调用卡券服务失败，则直接返回，待下一次执行
                var orginCoupons = coupon2Service.getCouponList(order.getMallId(), order.getUserId(), notFinalStateShareDetailList.stream().map(TuanShareDetail::getTuanOrderItemId).distinct().collect(Collectors.toList()));
                if (orginCoupons == null)
                    return CodeEnum.TuanGoodsInfoNotFound.getCode();

                for (TuanShareDetail itemDetail : notFinalStateShareDetailList) {
                    OrderItem currentOrderItem = orderItems.stream().filter(p -> p.getId().equals(itemDetail.getTuanOrderItemId())).findFirst().orElse(null);
                    if (currentOrderItem != null && (currentOrderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode() || currentOrderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode())) {
                        continue;
                    }
                    if (!orginCoupons.containsKey(itemDetail.getTuanOrderItemId())) continue;
                    // 找到订单项下边的所有券列表
                    var couponItemList = orginCoupons.get(itemDetail.getTuanOrderItemId());
                    var couponDetail = couponItemList.stream().filter(p -> p.getCouponId() == (itemDetail.getCouponId())).findFirst().orElse(null);
                    if (couponDetail == null || (couponDetail.getUseState() != UseCouponState.Expire.getCode() && couponDetail.getUseState() != UseCouponState.Abandoned.getCode() && couponDetail.getUseState() != UseCouponState.GroupbuyCancel.getCode())) {
                        isAllFinalState = false;
                        break;
                    }
                }
            }

            // 如果券状态不是终结状态，则终结此次任务
            if (!isAllFinalState) {
                return CodeEnum.NotShareFinalState.getCode();
            }
            // 支付中心抽佣支付账号Id
            long mallCommissionMchId = 0;

            // 是否继续执行下一步
            boolean isExecuteNextStep = true;

            // 如果不存在商场抽佣，则终结
            boolean isExistCommission = shareDetailList.stream().anyMatch(p -> p.getMallCommissionAmount() > 0 && p.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0 && p.getVerificationType() == CouponVerificationType.ShopVerification.getCode()
                    && (p.getShareStatus() == TuanShareStatus.Success.getCode() || p.getShareStatus() == TuanShareStatus.Sharing.getCode()));

            // 存在商场需要抽佣得
            if (isExistCommission) {
                List<TuanShareOrder> shareOrderList = tuanShareOrderRepository.getListByTuanOrderId(order.getMallId(), order.getId());

                TuanShareOrder commissionShareOrder = shareOrderList.stream().filter(p -> p.getShareType() == TuanShareType.Commission.getCode()).findFirst().orElse(null);
                if (commissionShareOrder == null || commissionShareOrder.getShareStatus() == TuanShareStatus.CreateFailed.getCode()) {
                    // 获取团购全局配置
                    GlobalConfig globalConfig = orderCommonService.getGlobalConfig(order.getMallId());
                    if (globalConfig != null && globalConfig.getSharingConfig() != null) {
                        mallCommissionMchId = globalConfig.getSharingConfig().getMallCommissionMchId();
                    }
                    if (mallCommissionMchId <= 0) {
                        return CodeEnum.ShareFailed.getCode();
                    }

                    long commissionAmount = shareDetailList.stream().filter(p -> p.getMallCommissionAmount() > 0 && p.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0 && p.getVerificationType() == CouponVerificationType.ShopVerification.getCode()
                            && (p.getShareStatus() == TuanShareStatus.Sharing.getCode() || p.getShareStatus() == TuanShareStatus.Success.getCode())).mapToLong(x -> x.getMallCommissionAmount()).sum();
                    if (commissionAmount > 0) {

                        if (commissionShareOrder == null) {
                            commissionShareOrder = new TuanShareOrder();
                            commissionShareOrder.setId(IdBuilderUtil.createTuanShareOrderId(order.getUserId()));
                            commissionShareOrder.setTuanId(order.getTuanId());
                            commissionShareOrder.setShareAmount(commissionAmount);
                            commissionShareOrder.setShareType(TuanShareType.Commission.getCode());
                            commissionShareOrder.setCreateTime(LocalDateTime.now());
                            commissionShareOrder.setShopId(0L);
                            commissionShareOrder.setShareStatus(TuanShareStatus.Waiting.getCode());
                            commissionShareOrder.setTuanOrderId(order.getId());
                            commissionShareOrder.setMallId(order.getMallId());
                            commissionShareOrder.setMchId(mallCommissionMchId);
                        }

                        AsyncShareOrderRequest request = new AsyncShareOrderRequest();
                        request.setSharingDataExtend(new AsyncSharingDataExtend());
                        request.setPayTarget(PayApp.Tuan.getCode());
                        request.setMallId(order.getMallId());
                        request.setOrderNo(order.getId());
                        request.setMchId(mallCommissionMchId);

                        request.getSharingDataExtend().setSharingData(new ArrayList<>());
                        // 添加抽佣账号
                        SharingData sharingData = new SharingData();
                        sharingData.setAmount(BigDecimal.valueOf(commissionAmount * 0.01));
                        sharingData.setType(ProfitShareType.Commission.getCode());
                        sharingData.setDescription(ProfitShareType.Commission.getDesc() != null ? ProfitShareType.Commission.getDesc() : "商场抽佣");
                        sharingData.setMchId(mallCommissionMchId);
                        sharingData.setShopId(0L);
                        sharingData.setShareOrderNo(commissionShareOrder.getId());
                        request.getSharingDataExtend().getSharingData().add(sharingData);

                        var res = payCenterApiClient.asyncCreateShareOrder(request);

                        if (res.getCode() == 1 && res.getData() != null && res.getData().isSuccess() && res.getData().getShareOrderList() != null && !res.getData().getShareOrderList().isEmpty()) {
                            TuanShareOrder finalCommissionShareOrder = commissionShareOrder;
                            String payShareOrderId = res.getData().getShareOrderList().stream().filter(p -> p.getOrderNo().equals(finalCommissionShareOrder.getId())).findFirst().map(SharePaymentOrderResponse::getPayShareOrderId).orElse("");
                            commissionShareOrder.setPayShareOrderId(payShareOrderId);
                            commissionShareOrder.setShareStatus(TuanShareStatus.Sharing.getCode());
                        } else {
                            commissionShareOrder.setErrMsg(String.format("%s:%s", res.getCode(), res.getMessage()));
                            commissionShareOrder.setShareStatus(TuanShareStatus.CreateFailed.getCode());
                            isExecuteNextStep = false;
                        }
                        commissionShareOrder.setUpdateTime(LocalDateTime.now());
                        tuanShareOrderRepository.saveOrUpdate(commissionShareOrder);
                    }
                }
            }
            if (isExecuteNextStep && orderExtend.getEnableShareProfit() && orderExtend.getFreezeStatus() != FundFreezeStatus.UnFreezing.getCode() && orderExtend.getFreezeStatus() != FundFreezeStatus.UnFreezed.getCode()) {

                // TODO是否每次都要换团购完结分账单
                String tuanFinishShareOrderId = IdBuilderUtil.createTuanFinishShareOrderId(order.getUserId());
                SharingFinishOrderRequest finishRequest = new SharingFinishOrderRequest();
                finishRequest.setMallId(order.getMallId());
                finishRequest.setOrderNo(order.getId());
                finishRequest.setSharingOrderNo(tuanFinishShareOrderId);
                finishRequest.setDescription("团购解冻");
                finishRequest.setPayTarget((int) PayApp.Tuan.getCode());

                // 调用完结分账接口
                var resFinish = payCenterApiClient.sharingFinishOrder(finishRequest);

                if (resFinish.getCode() == 1 && resFinish.getData() != null && !StringUtils.isEmpty(resFinish.getData().getPayFinishSharingOrderId())) {
                    orderExtend.setPayFinishShareOrderId(resFinish.getData().getPayFinishSharingOrderId());
                    orderExtend.setFreezeStatus(FundFreezeStatus.UnFreezing.getCode());
                    orderExtend.setTuanFinishShareOrderId(tuanFinishShareOrderId);
                    orderCommonService.updateUnFreezeInfo(orderExtend);
                    return CodeEnum.SUCCESS.getCode();
                } else {
                    orderExtend.setTuanFinishShareOrderId(tuanFinishShareOrderId);
                    orderCommonService.updateUnFreezeInfo(orderExtend);
                    return CodeEnum.ShareFailed.getCode();
                }
            }
            return CodeEnum.SUCCESS.getCode();
        } catch (Exception e) {
            log.error("", e);
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
        return CodeEnum.SUCCESS.getCode();
    }

    /**
     * 执行查询分账明细券使用状态处理任务
     */
    public int doQueryShareDetailCouponStatusProcess(String orderId) {
        Order order = orderRepository.getOrder(orderId);
        if (order == null)
            return CodeEnum.OrderNotFound.getCode();
        OrderExtend orderExtend = orderCommonService.getOrderExtend(orderId);

        if (orderExtend == null || !orderExtend.getEnableShareProfit())
            return CodeEnum.OrderNotFound.getCode();

        // 获取全部订单项
        List<OrderItem> orderItems = orderCommonService.getOrderItemsByOrderId(orderId);
        if (orderItems == null || orderItems.isEmpty())
            return CodeEnum.OrderItemNotFound.getCode();

        var tuan = tuanRep.getTuan(order.getMallId(), order.getTuanId());

        // 获取订单下全部订单项
        List<OrderItem> orderItemList = orderItemRepository.getOrderItemsByOrderId(order.getId());

        // 资源Id
        String resourceId = String.format("sharedetailcouponstatus_%s", order.getId());
        int lockExpire = 1000;
        RLock lockResult = redissonClient.getLock(resourceId);
        try {
            if (!lockResult.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return CodeEnum.ResourceBusy.getCode();
            }

            // 获取券分账明细
            List<TuanShareDetail> shareDetailList = tuanShareDetailRepository.getListByTuanOrderId(order.getMallId(), order.getId(), false);
            if (shareDetailList == null || shareDetailList.isEmpty()) {
                return CodeEnum.TuanGoodsInfoNotFound.getCode();
            }
            // 如果调用卡券服务失败，则直接返回，待下一次执行
            var orginCoupons = coupon2Service.getCouponList(order.getMallId(), order.getUserId(), orderItems.stream().map(OrderItem::getId).collect(Collectors.toList()));
            if (orginCoupons == null || orginCoupons.isEmpty())
                return CodeEnum.TuanGoodsInfoNotFound.getCode();

            for (TuanShareDetail itemDetail : shareDetailList) {
                if (itemDetail.getShareStatus() == TuanShareStatus.Sharing.getCode() || itemDetail.getShareStatus() == TuanShareStatus.Success.getCode() || itemDetail.getShareStatus() == TuanShareStatus.NotNeedShare.getCode()) {
                    continue;
                }
                if (!orginCoupons.containsKey(itemDetail.getTuanOrderItemId())) continue;
                // 找到订单项下边的所有券列表
                List<GetCouponListByBusinessIDsOut> couponList = orginCoupons.get(itemDetail.getTuanOrderItemId());
                if (couponList == null || couponList.size() <= 0) continue;
                GetCouponListByBusinessIDsOut couponInfo = couponList.stream().filter(x -> x.getCouponId() == (itemDetail.getCouponId())).findFirst().orElse(null);

                if (couponInfo == null) continue;

                OrderItem currentOrderItem = orderItemList.stream().filter(p -> p.getId().equals(itemDetail.getTuanOrderItemId())).findFirst().orElse(null);

                TuanCouponUseStatus tuanCouponUseStatus = getTuanCouponUseStatus(couponInfo.getUseState());
                // 获取本订单项下所有的分账明细
                List<TuanShareDetail> currentOrderItemShareDetailList = shareDetailList.stream().filter(p -> p.getTuanOrderItemId().equals(itemDetail.getTuanOrderItemId())).collect(Collectors.toList());
                TuanShareStatus tuanShareStatus = getTuanShareStatus(couponInfo.getUseState(), tuan, currentOrderItem, currentOrderItemShareDetailList);
                if (tuanCouponUseStatus.getCode() == itemDetail.getCouponStatus() && tuanShareStatus.getCode() == itemDetail.getShareStatus()) {
                    continue;
                }
                itemDetail.setCouponStatus(tuanCouponUseStatus.getCode());
                itemDetail.setShareStatus(tuanShareStatus.getCode());
                itemDetail.setUpdateTime(LocalDateTime.now());
                tuanShareDetailRepository.updateById(itemDetail);
            }

            if (shareDetailList.stream().anyMatch(p -> p.getShareStatus() == TuanShareStatus.Sharing.getCode())) {
                return CodeEnum.NotShareFinalState.getCode();
            }

            // 处理订单分账状态
            if (orderExtend.getShareStatus() == TuanShareStatus.Success.getCode() || orderExtend.getShareStatus() == TuanShareStatus.NotNeedShare.getCode()) {
                return CodeEnum.SUCCESS.getCode();
            }

            // 不许退款
            if (!tuan.getCanRefund() && !tuan.getExpireAutoRefund()) {
                // 存在分账成功的
                if (shareDetailList.stream().anyMatch(p -> p.getShareStatus() == TuanShareStatus.Success.getCode())) {
                    // 1:部分券分账完成，其余券全部过期
                    if (shareDetailList.stream().filter(p -> p.getShareStatus() == TuanShareStatus.Waiting.getCode() || p.getShareStatus() == TuanShareStatus.NotNeedShare.getCode()).allMatch(x -> x.getCouponStatus() == TuanCouponUseStatus.Expire.getCode())) {
                        orderExtend.setShareStatus(TuanShareStatus.Success.getCode());
                        orderCommonService.updateOrderExtendShareStatus(order.getId(), orderExtend.getShareStatus());
                    }
                } else {
                    // 2.不存在分账中的，并且券全部过期，无需分账
                    if (orginCoupons.values().stream().allMatch(p -> p.stream().allMatch(x -> x.getUseState() == UseCouponState.Expire.getCode()))) {
                        orderExtend.setShareStatus(TuanShareStatus.NotNeedShare.getCode());
                        orderCommonService.updateOrderExtendShareStatus(order.getId(), orderExtend.getShareStatus());
                    }
                }
            } else {
                // 存在分账成功的
                if (shareDetailList.stream().anyMatch(p -> p.getShareStatus() == TuanShareStatus.Success.getCode())) {
                    // 部分券分账完成，其余券全部过期或者退款
                    // 获取没有分账完成的项
                    List<TuanShareDetail> notSharedList = shareDetailList.stream().filter(p -> p.getShareStatus() != TuanShareStatus.Success.getCode()).toList();
                    if (!notSharedList.isEmpty()) {
                        // 去重,获取未分账完成的订单项Id，
                        List<String> orderItemIdlist = notSharedList.stream().map(TuanShareDetail::getTuanOrderItemId).distinct().toList();
                        // 获取非退款完成的订单项
                        List<OrderItem> notFinalStateOrderItemList = orderItemList.stream().filter(x -> orderItemIdlist.contains(x.getId()) && x.getRefundStatus() != OrderRefundStatus.Refunded.getCode() && x.getRefundStatus() != OrderRefundStatus.AuditSuccess.getCode()).toList();

                        if (!notFinalStateOrderItemList.isEmpty()) {
                            List<TuanShareDetail> notFinalStateShareDetailList = notSharedList.stream().filter(p -> notFinalStateOrderItemList.stream().map(OrderItem::getId).toList().contains(p.getTuanOrderItemId())).toList();

                            if (!notFinalStateShareDetailList.isEmpty() && notFinalStateShareDetailList.stream().allMatch(p -> p.getCouponStatus() == TuanCouponUseStatus.Expire.getCode())) {
                                orderExtend.setShareStatus(TuanShareStatus.Success.getCode());
                                orderCommonService.updateOrderExtendShareStatus(order.getId(), orderExtend.getShareStatus());
                            }
                        } else {
                            // 分账完成，其余退款完成
                            orderExtend.setShareStatus(TuanShareStatus.Success.getCode());
                            orderCommonService.updateOrderExtendShareStatus(order.getId(), orderExtend.getShareStatus());
                        }
                    } else {
                        orderExtend.setShareStatus(TuanShareStatus.Success.getCode());
                        orderCommonService.updateOrderExtendShareStatus(order.getId(), orderExtend.getShareStatus());
                    }
                } else {
                    // 全部退款，无需分账
                    if (orderItemList.stream().allMatch(p -> p.getRefundStatus() == OrderRefundStatus.Refunded.getCode() || p.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode())) {
                        orderExtend.setShareStatus(TuanShareStatus.NotNeedShare.getCode());
                        orderCommonService.updateOrderExtendShareStatus(order.getId(), orderExtend.getShareStatus());
                    } else {
                        // 券全部过期
                        if (shareDetailList.stream().filter(p -> p.getShareStatus() == TuanShareStatus.Waiting.getCode() || p.getShareStatus() == TuanShareStatus.NotNeedShare.getCode()).allMatch(x -> x.getCouponStatus() == TuanCouponUseStatus.Expire.getCode())) {
                            orderExtend.setShareStatus(TuanShareStatus.NotNeedShare.getCode());
                            orderCommonService.updateOrderExtendShareStatus(order.getId(), orderExtend.getShareStatus());
                        }
                    }
                }
            }

            return CodeEnum.SUCCESS.getCode();
        } catch (Exception e) {
            log.error("", e);
        } finally {
            if (lockResult.isHeldByCurrentThread()) {
                lockResult.unlock();
            }
        }
        return CodeEnum.SUCCESS.getCode();
    }

    /**
     处理发券失败自动退款
     */
    public ResponseModel<RefundOrder> doSendCouponFailedAutoRefund(Order order, List<OrderItem> deliveryFailOrderItems, List<String> orderItemIds) {
        var orderGoodsInfoList = orderCommonService.getOrderGoodsInfosByOrderItemIds(orderItemIds);
        List<OrderItem> canRefundOrderItem = new ArrayList<>();

        var existRefundItemList = refundOrderItemRepository.getRefundOrderItemsByOrderItemIds(orderItemIds);

        final int pageSize = 10;
        int total = deliveryFailOrderItems.size();
        int curPage = 1;
        int totalPage = 0;
        if (total % pageSize == 0) {
            totalPage = total / pageSize;
        } else {
            totalPage = (total / pageSize) + 1;
        }

        Map<String, List<GetCouponListByBusinessIDsOut>> allCoupons = new HashMap<>();

        while (curPage <= totalPage) {
            Map<String, List<GetCouponListByBusinessIDsOut>> coupons = coupon2Service.getCouponList(order.getMallId(), order.getUserId(),
                    orderItemIds.stream().skip((long) pageSize * (curPage - 1)).limit(pageSize).collect(Collectors.toList()));
            if (coupons != null && !coupons.isEmpty()) {
                allCoupons.putAll(coupons);
            }
            curPage++;
        }

        for (OrderItem orderItem : deliveryFailOrderItems) {
            if (!allCoupons.isEmpty() && allCoupons.containsKey(orderItem.getId())) continue;

            List<OrderGoodsInfo> itemOrderGoodsInfoList = orderGoodsInfoList.stream().filter(p -> p.getOrderItemId().equals(orderItem.getId())).toList();
            RefundOrderItem refundOrderItem = existRefundItemList.stream().filter(a -> a.getOrderItemId().equals(orderItem.getId())).findFirst().orElse(null);

            if (itemOrderGoodsInfoList.stream().noneMatch(p -> p.getCouponId() > 0) && refundOrderItem == null) {
                canRefundOrderItem.add(orderItem);
            }
        }

        if (canRefundOrderItem.isEmpty()) {
            return new ResponseModel<>(CodeEnum.SUCCESS);
        }

        RefundOrder refundOrder = new RefundOrder();
        refundOrder.setRefundType(OrderRefundType.System.getCode());
        refundOrder.setApplyTime(LocalDateTime.now());
        refundOrder.populateOrderInfo(order);

        if (canRefundOrderItem.stream().anyMatch(o -> o.getItemCash().compareTo(BigDecimal.ZERO) > 0)) {
            refundOrder.setRefundFlow(order.isPayOrderCreated() ? OrderRefundFlow.PayCenter.getCode() : OrderRefundFlow.TuanManual.getCode());
        } else {
            refundOrder.setRefundFlow(OrderRefundFlow.FullScore.getCode());
        }

        OrderRefundStatus refundStatus = OrderRefundStatus.None;
        if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
            refundStatus = OrderRefundStatus.AuditSuccess;
        } else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
            refundStatus = OrderRefundStatus.Refunded;
        }

        refundOrder.setRefundTarget(OrderRefundTarget.PayChannel.getCode());
        refundOrder.setRefundStatus(refundStatus.getCode());
        refundOrder.setRefundReason("发券失败，自动退款");

        if (refundStatus == OrderRefundStatus.AuditSuccess) {
            refundOrder.setAuditTime(LocalDateTime.now());
        }
        String refundOrderId = IdBuilderUtil.createRefundOrderId(refundOrder.getId(), refundOrder.getUserId());
        refundOrder.setId(refundOrderId);
        List<RefundOrderItem> refundItemList = new ArrayList<>();
        List<OrderItemLog> logs = new ArrayList<>();

        int needReturnStock = 0;

        for (OrderItem orderItem : canRefundOrderItem) {
            if (!StringUtils.isEmpty(orderItem.getRefundOrderId())) {
                continue;
            }
            RefundOrderItem refundOrderItem = new RefundOrderItem();
            refundOrderItem.setOrderItemId(orderItem.getId());
            refundOrderItem.setRefundOrderId(refundOrderId);
            refundOrderItem.setMallId(orderItem.getMallId());
            refundItemList.add(refundOrderItem);

            refundOrder.setCash(refundOrder.getCash().add(orderItem.getItemCash()));
            refundOrder.setScore(refundOrder.getScore().add(orderItem.getItemScore()));

            OrderItemLog orderItemLog = new OrderItemLog(orderItem);
            orderItemLog.setOldRefundOrderId(orderItem.getRefundOrderId());
            orderItemLog.setNewRefundOrderId(refundOrderId);
            orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
            orderItemLog.setNewRefundStatus(refundStatus.getCode());
            logs.add(orderItemLog);

            orderItem.setRefundOrderId(refundOrderId);
            orderItem.setRefundStatus(refundStatus.getCode());

            needReturnStock++;
        }

        OrderItemLog orderLog = new OrderItemLog(order);
        orderLog.setOldRefundStatus(order.getSystemRefundStatus());
        orderLog.setNewRefundStatus(refundStatus.getCode());
        orderLog.setOldRefundOrderId(order.getSystemRefundOrderId());
        orderLog.setNewRefundOrderId(refundOrderId);
        if (order.getCashPayStatus() != MoneyPayStatus.Payed.getCode()) {
            orderLog.setOldCashPayStatus(order.getCashPayStatus());
            orderLog.setNewCashPayStatus(MoneyPayStatus.Payed.getCode());
        }
        logs.add(orderLog);

        order.setSystemRefundStatus(refundStatus.getCode());
        order.setSystemRefundOrderId(refundOrderId);

        if (order.getUsedScore() > 0 && order.getScoreStatus() == OrderResourceStatus.Consumed.getCode() && refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
            refundOrder.setScoreRefundStatus(OrderResourceStatus.Returning.getCode());
        } else {
            refundOrder.setScore(BigDecimal.valueOf(0));
            refundOrder.setScoreRefundStatus(OrderResourceStatus.None.getCode());
        }

        boolean insertSuccess = orderTransService.insertSystemRefundOrder(refundOrder, order, refundItemList, canRefundOrderItem, logs);
        if (insertSuccess) {
            if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                addReturnScoreTask(refundOrderId);
            }

            boolean isCreateRefundOrder = true;
            if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
                var createPayCenterResult = createPayCenterRefundOrder(refundOrder);
                if (createPayCenterResult.getCode() != CodeEnum.SUCCESS.getCode()) {
                    isCreateRefundOrder = false;
                }
            }

            if (isCreateRefundOrder) {
                if (needReturnStock > 0) {
                    tuanService.rollbackStock(order.getTuanId(), needReturnStock, order.getId());

                    var orderExtend = orderCommonService.getOrderExtend(order.getId());

                    if (orderExtend != null) {
                        if (orderGoodsInfoList.stream().noneMatch(p -> p.getCouponId() > 0)) {
                            if (orderExtend.getActivityRuleIds() != null && !orderExtend.getActivityRuleIds().isEmpty()) {
                                tuanService.createRollbackActivityOrder(order.getTuanId(), order.getUserId(), order.getMallId(), order.getId(), false);
                            }
                        }
                        if (orderExtend.getBuyLimitExtend() != null) {
                            if (orderExtend.getBuyLimitExtend().getGeneralDeducted()) {
                                tuanService.createRollbackUserBuyLimitTask(order.getTuanId(), order.getUserId(), needReturnStock, order.getId(), OrderStatus.Payed);
                            }
                            if (orderExtend.getBuyLimitExtend().getMonthDeducted()) {
                                tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), needReturnStock, order.getId(), OrderStatus.Payed, BuyLimitType.Month);
                            } else if (orderExtend.getBuyLimitExtend().getWeekDeducted()) {
                                tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), needReturnStock, order.getId(), OrderStatus.Payed, BuyLimitType.Week);
                            } else if (orderExtend.getBuyLimitExtend().getDayDeducted()) {
                                tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), needReturnStock, order.getId(), OrderStatus.Payed, BuyLimitType.Day);
                            }
                        }
                    }
                }
                return new ResponseModel<>(CodeEnum.SUCCESS);
            }
        }

        return new ResponseModel<>(CodeEnum.FAIL);
    }

    /**
     退还积分失败
     */
    boolean returnScoreFailed(RefundOrder refundOrder) {
        boolean success = true;
        if (refundOrder.getScoreRefundStatus() == OrderResourceStatus.Returned.getCode() || refundOrder.getScoreRefundStatus() == OrderResourceStatus.ReturnFailed.getCode()) {
            return success;
        }

        var orderItems = orderItemRepository.getOrderItemsByRefundOrderId(refundOrder.getOrderId(), refundOrder.getId());
        if (orderItems == null || orderItems.isEmpty()) {
            return true;
        }
        List<OrderItemLog> logs = new ArrayList<>(orderItems.size() + 1);
        for (OrderItem orderItem : orderItems) {
            OrderItemLog orderItemLog = new OrderItemLog(orderItem);
            orderItemLog.setOldScoreStatus(orderItem.getScoreStatus());
            orderItemLog.setNewScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
            orderItemLog.setContent("积分退还失败");
            orderItemLog.setVersion(orderItemLog.getVersion() + 1);
            logs.add(orderItemLog);
            orderItem.setScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
        }
        RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
        refundOrderLog.setOldScoreRefundStatus(refundOrder.getScoreRefundStatus());
        refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
        refundOrder.setScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
        success = orderTransService.updateRefundOrder(refundOrder, refundOrderLog, null, orderItems, logs);
        return success;
    }

    /**
     运行退还积分Task
     */
    boolean runReturnScoreTask(RefundOrder refundOrder) {
        boolean isRollBackScore = false;

        var refundOrderItems = orderItemRepository.getOrderItemsByRefundOrderId(refundOrder.getOrderId(), refundOrder.getId());
        if (refundOrderItems == null || refundOrderItems.isEmpty()) {
            return false;
        }
        if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 && refundOrder.getScoreRefundStatus() != OrderResourceStatus.Returned.getCode()) {
            BonusPostRequest bonusRequest = new BonusPostRequest();
            bonusRequest.setMallId(refundOrder.getMallId());
            bonusRequest.setBonus(refundOrder.getScore().doubleValue());
            bonusRequest.setUserId(refundOrder.getUserId());
            bonusRequest.setBonusAction(BonusAction.Groupon_Redu_Return.getCode());
            bonusRequest.setBonusTime(LocalDateTime.now());
            bonusRequest.setRefId(refundOrder.getId());
            bonusRequest.setReason("积分抵团购退还");

            var bonusResponse = userApiClient.modifyVipBonus(bonusRequest);
            if (bonusResponse.code == CodeEnum.SUCCESS.getCode() || bonusResponse.code == 3) {
                List<OrderItemLog> logs = new ArrayList<>(refundOrderItems.size());
                for (OrderItem item : refundOrderItems) {
                    OrderItemLog itemLog = new OrderItemLog(item);
                    itemLog.setContent("积分抵团购退还积分");
                    itemLog.setOldScoreStatus(item.getScoreStatus());
                    itemLog.setNewScoreStatus(OrderResourceStatus.Returned.getCode());
                    logs.add(itemLog);
                    item.setScoreStatus(OrderResourceStatus.Returned.getCode());
                    if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                        item.setRefundTime(LocalDateTime.now());
                    }
                }
                refundOrder.setScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                RefundOrderLog log = new RefundOrderLog(refundOrder);
                log.setContent("积分抵团购退还积分");
                log.setOldScoreRefundStatus(refundOrder.getScoreRefundStatus());
                log.setNewScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                    refundOrder.setRefundTime(LocalDateTime.now());
                    addTuanRefundMQ(refundOrder);
                }
                isRollBackScore = orderTransService.updateRefundOrder(refundOrder, log, null, refundOrderItems, logs);
            }
        } else {
            isRollBackScore = true;
        }
        return isRollBackScore;
    }

    /**
     * 异步冻结卡券
     */
    public boolean doRefundOrderFreezeCoupon(Order order, String refundOrderId, boolean isExpire, int refundNum) {
        var orderItems = orderItemRepository.getOrderItemsByRefundOrderId(order.getId(), refundOrderId);
        if (orderItems == null || orderItems.isEmpty()) {
            return false;
        }
        RefundOrder refundOrder = refundOrderRepository.getRefundOrder(refundOrderId);
        if (refundOrder == null) {
            return false;
        }
        RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
        refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());
        List<OrderItemLog> logs = new ArrayList<>();

        if (isExpire) {
            Set<Integer> terminalStatuses = Set.of(
                    OrderRefundStatus.Auditing.getCode(),
                    OrderRefundStatus.AuditSuccess.getCode(),
                    OrderRefundStatus.Refunded.getCode(),
                    OrderRefundStatus.ManualRefund.getCode(),
                    OrderRefundStatus.AuditFail.getCode(),
                    OrderRefundStatus.RefundFailed.getCode()
            );
            if (terminalStatuses.contains(refundOrder.getRefundStatus())) {
                return true;
            }

            for (OrderItem orderItem : orderItems) {
                OrderItemLog log = new OrderItemLog(orderItem);
                log.setOldCouponStatus(orderItem.getCouponStatus());
                log.setNewCouponStatus(CouponStatus.Normal.getCode());
                log.setContent("冻结失败");
                orderItem.setCouponStatus(CouponStatus.Normal.getCode());
                log.setOldRefundStatus(orderItem.getRefundStatus());
                log.setNewRefundStatus(OrderRefundStatus.AuditFail.getCode());
                orderItem.setRefundStatus(OrderRefundStatus.AuditFail.getCode());
                logs.add(log);
            }
            refundOrderLog.setNewOrderRefundStatus(OrderRefundStatus.AuditFail.getCode());
            refundOrder.setRefundStatus(OrderRefundStatus.AuditFail.getCode());
            refundOrderLog.setContent("冻结卡券异常");

            return orderTransService.updateRefundOrder(refundOrder, refundOrderLog, null, orderItems, logs);
        } else {
            var tuanInfo = tuanRep.getTuan(order.getMallId(), order.getTuanId());
            if (refundOrder.getRefundStatus() == OrderRefundStatus.Auditing.getCode()) {
                if (tuanInfo != null && tuanInfo.getNeedRefundAudit() != null && tuanInfo.getNeedRefundAudit() == false) {
                    ResponseModel<Void> refundResult = autoAuditRefundOrderBusinessProcessing(refundOrderId, OrderRefundStatus.Auditing, OrderRefundStatus.AuditSuccess);
                    return refundResult.getCode() == CodeEnum.SUCCESS.getCode();
                }
            }

            List<OrderItem> selectedRefundOrderItemList;
            final int pageSize = 10;
            List<String> orderItemIds = orderItems.stream().map(OrderItem::getId).toList();
            int total = orderItems.size();
            int curPage = 1;
            int totalPage = 0;
            if (total % pageSize == 0) {
                totalPage = total / pageSize;
            } else {
                totalPage = (total / pageSize) + 1;
            }

            Map<String, List<GetCouponListByBusinessIDsOut>> allCoupons = new HashMap<>();

            while (curPage <= totalPage) {
                Map<String, List<GetCouponListByBusinessIDsOut>> coupons = coupon2Service.getCouponList(order.getMallId(), order.getUserId(),
                        orderItemIds.stream().skip((long) pageSize * (curPage - 1)).limit(pageSize).collect(Collectors.toList()));
                if (coupons != null && !coupons.isEmpty()) {
                    allCoupons.putAll(coupons);
                }
                curPage++;
            }

            List<OrderItem> canSelectedRefundOrderItemList = new ArrayList<>();
            for (OrderItem item : orderItems) {
                if (!allCoupons.containsKey(item.getId())) continue;
                List<GetCouponListByBusinessIDsOut> couponList = allCoupons.get(item.getId());
                if (couponList == null || couponList.size() <= 0) continue;
                boolean isRefund = (item.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode());
                boolean isAllNormal = couponList.stream().allMatch(x -> (x.getUseState() == UseCouponState.Normal.getCode() || x.getUseState() == UseCouponState.Expire.getCode()) && x.getState() == 3);
                if (!isRefund && isAllNormal) {
                    canSelectedRefundOrderItemList.add(item);
                }
            }

            if (canSelectedRefundOrderItemList.size() < refundNum) {
                return false;
            } else {
                selectedRefundOrderItemList = canSelectedRefundOrderItemList.stream().skip(0).limit(refundNum).collect(Collectors.toList());
            }

            try {
                for (OrderItem orderItem : selectedRefundOrderItemList) {
                    boolean success = coupon2Service.freezeCouponV2(true, order.getMallId(), order.getUserId(), orderItem.getId(), order.getUserId(), orderItem.getNickName(), false);
                    if (!success) {
                        return false;
                    }
                    OrderItemLog log = new OrderItemLog(orderItem);
                    log.setOldRefundStatus(orderItem.getRefundStatus());
                    log.setNewRefundStatus(OrderRefundStatus.Auditing.getCode());
                    orderItem.setRefundStatus(OrderRefundStatus.Auditing.getCode());
                    logs.add(log);
                }
                refundOrderLog.setNewOrderRefundStatus(OrderRefundStatus.Auditing.getCode());
                refundOrder.setRefundStatus(OrderRefundStatus.Auditing.getCode());
                refundOrderLog.setContent("冻结卡券成功");

                boolean isSuccess = orderTransService.updateRefundOrder(refundOrder, refundOrderLog, null, selectedRefundOrderItemList, logs);
                if (isSuccess) {
                    log.info("进入自动审核流程");
                    if (tuanInfo != null && tuanInfo.getNeedRefundAudit() != null && tuanInfo.getNeedRefundAudit() == false) {
                        log.info("进入自动审核流程22");
                        var refundResult = autoAuditRefundOrderBusinessProcessing(refundOrderId, OrderRefundStatus.Auditing, OrderRefundStatus.AuditSuccess);
                        return refundResult.getCode() == CodeEnum.SUCCESS.getCode();
                    }
                }
                return isSuccess;
            } catch (Exception ex) {
                for (OrderItem orderItem : selectedRefundOrderItemList) {
                    OrderItemLog orderItemLog = new OrderItemLog();
                    orderItemLog.setOrderId(orderItem.getOrderId());
                    orderItemLog.setOrderItemId(orderItem.getId());
                    orderItemLog.setOldCouponStatus(orderItem.getCouponStatus());
                    orderItemLog.setNewCouponStatus(CouponStatus.Unknow.getCode());
                    orderItemLog.setVersion(orderItem.getVersion() + 1);
                    String msg = String.format("冻结卡券异常，%s", ex.getMessage());
                    if (msg.length() > 200) {
                        msg = msg.substring(0, 200);
                    }
                    orderItemLog.setContent(msg);
                    orderItem.setCouponStatus(CouponStatus.Unknow.getCode());
                    if (!updateOrderItem(orderItem, orderItemLog)) {
                        log.error("更新订单详情卡券状态失败，orderId:{}, orderItemId:{}, userId:{}, 冻结卡券异常, {}", orderItem.getOrderId(), orderItem.getId(), order.getUserId(), ex);
                    } else {
                        coupon2Service.freezeCouponV2(false, orderItem.getMallId(), order.getUserId(), orderItem.getId(), order.getUserId(), orderItem.getNickName(), false);
                    }
                }
            }
            return true;
        }
    }

    /**
     * 自动审核退款单业务处理
     */
    private ResponseModel<Void> autoAuditRefundOrderBusinessProcessing(String refundOrderId, OrderRefundStatus oldStauts, OrderRefundStatus newStauts) {
        try {
            if (StringUtils.isEmpty(refundOrderId)) {
                return new ResponseModel<>(CodeEnum.RefundOrderIdEmpty);
            }
            RefundOrder refundOrder = getRefundOrder(refundOrderId);
            if (refundOrder == null) {
                return new ResponseModel<>(CodeEnum.RefundOrderNotFound);
            }
            if (refundOrder.getRefundStatus() != oldStauts.getCode()) {
                return new ResponseModel<>(CodeEnum.InvalidRefundOrderStatus);
            }

            List<OrderItem> orderItems = null;
            Order order = null;
            List<OrderItemLog> logs = new ArrayList<>();
            order = orderRepository.getOrder(refundOrder.getOrderId());
            if (order == null) {
                return new ResponseModel<>(CodeEnum.OrderNotFound);
            }

            orderItems = orderItemRepository.getOrderItemsByRefundOrderId(refundOrder.getOrderId(), refundOrder.getId());
            if (orderItems == null || orderItems.isEmpty()) {
                return new ResponseModel<>(CodeEnum.OrderItemNotFound);
            }

            String content = "";
            boolean isReturnScore = false;
            for (OrderItem orderItem : orderItems) {
                if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
                    commitRefund(refundOrder);
                    content = String.format("%s 审核成功,提交支付中心退款成功了", "团购系统");
                } else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                    content = String.format("%s 审核成功,提交用户中心退积分成功了", "团购系统");
                }

                if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 && !isReturnScore) {
                    isReturnScore = commitReturnScore(refundOrder);
                }

                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());

                OrderRefundStatus currentStatus = newStauts;
                if (newStauts.getCode() == OrderRefundStatus.AuditSuccess.getCode() && refundOrder.getCash().compareTo(BigDecimal.ZERO) <= 0 && refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                    currentStatus = OrderRefundStatus.Refunded;
                }

                orderItemLog.setNewRefundStatus(currentStatus.getCode());
                orderItemLog.setContent(content);
                orderItem.setRefundStatus(currentStatus.getCode());

                RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());
                refundOrderLog.setNewOrderRefundStatus(currentStatus.getCode());
                refundOrderLog.setContent(content);

                if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 && newStauts.getCode() != OrderRefundStatus.AuditFail.getCode()) {
                    refundOrderLog.setOldScoreRefundStatus(refundOrder.getScoreRefundStatus());
                    orderItemLog.setOldScoreStatus(orderItem.getScoreStatus());
                    if (isReturnScore) {
                        refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                        refundOrder.setScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                        if (orderItem.getItemScore().compareTo(BigDecimal.ZERO) > 0) {
                            orderItemLog.setNewScoreStatus(OrderResourceStatus.Returned.getCode());
                            orderItem.setScoreStatus(OrderResourceStatus.Returned.getCode());

                            if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                                orderItem.setRefundTime(LocalDateTime.now());
                                refundOrder.setRefundTime(LocalDateTime.now());
                            }
                        }
                    } else {
                        refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
                        refundOrder.setScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
                        if (orderItem.getItemScore().compareTo(BigDecimal.ZERO) > 0) {
                            orderItemLog.setNewScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
                            orderItem.setScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
                        }
                    }
                }
                refundOrder.setAuditUser("团购系统");
                refundOrder.setAuditUserId(1L);
                refundOrder.setAuditTime(LocalDateTime.now());
                refundOrder.setRefundStatus(currentStatus.getCode());

                boolean success = orderTransService.refundSuccessSingleUpdate(orderItem, orderItemLog, refundOrder, refundOrderLog);

                if (newStauts == OrderRefundStatus.AuditSuccess && refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode() && refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                    coupon2Service.deleteCouponV2(refundOrder.getMallId(), refundOrder.getUserId(), orderItem.getId(), refundOrder.getAuditUser(), refundOrder.getAuditUserId());
                }

                try {
                    if (newStauts == OrderRefundStatus.AuditSuccess) {
                        log.info("创建OrderShareRefundHandleTaskKey任务");
                        OrderExtend orderExtend = orderCommonService.getOrderExtend(refundOrder.getOrderId());
                        LocalDateTime runTime = LocalDateTime.now().plusMinutes(5);
                        int autoShareHours = 0;
                        if (orderExtend.getAutoShareHours() > 0) {
                            autoShareHours = orderExtend.getAutoShareHours();
                        }
                        Map<String, Object> context = new HashMap<>();
                        context.put("mallId", order.getMallId());
                        context.put("orderid", order.getId());

                        TaskInfo taskInfo = new TaskInfo();
                        taskInfo.setId(refundOrder.getId());
                        taskInfo.setKey(TaskConstant.OrderShareRefundHandleTaskKey);
                        taskInfo.setContext(context);
                        taskInfo.setCustomRunTime(runTime.plusHours(autoShareHours));
                        taskCenter.createTask(taskInfo);
                    }
                } catch (Exception e) {
                    // ignore
                }
            }

            if (isReturnScore && refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode() && refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                addTuanRefundMQ(refundOrder);
            }

            return new ResponseModel<>(CodeEnum.SUCCESS);
        } catch (Exception ex) {
            log.error("", ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        }
    }

    public boolean insertRefundOrder(RefundOrder refundOrder, List<RefundOrderItem> refundOrderItems, List<OrderItem> orderItems, List<OrderItemLog> orderItemLogs) {
        try {
            for (OrderItemLog orderItemLog : orderItemLogs) {
                orderItemLog.generateId();
                orderItemLog.setTime(LocalDateTime.now());
            }
            return orderTransService.updateRefundOrder(refundOrder, refundOrderItems, orderItemLogs, orderItems);
        } catch (Exception ex) {
            log.error("", ex);
        }
        return false;
    }

    public boolean freezeCouponFailed(boolean isFreeze, TaskRunInfo message) {
        OrderItem orderItem = orderItemRepository.getOrderItem(message.getInfoId());
        if (orderItem.getCouponStatus() != CouponStatus.Unknow.getCode()) {
            return true;
        }
        OrderItemLog log = new OrderItemLog(orderItem);
        log.setOldCouponStatus(orderItem.getCouponStatus());
        log.setNewCouponStatus(CouponStatus.Normal.getCode());
        log.setContent(isFreeze ? "冻结失败" : "解冻失败");
        orderItem.setCouponStatus(CouponStatus.Normal.getCode());
        return updateOrderItem(orderItem, log);
    }

    public boolean runFreezeCouponTask(boolean isFreeze, TaskRunInfo message) {
        String mallIdStr = message.getContext().get("mallId").toString();
        String userIdStr = message.getContext().get("userId").toString();
        String resourceId = String.format("%s%s%s%s", isFreeze ? "freeze" : "unfreeze", mallIdStr, userIdStr, message.getInfoId());

        int expire = 1000;
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return false;
            }
            long mallId = Long.parseLong(mallIdStr);
            long userId = Long.parseLong(userIdStr);
            OrderItem orderItem = null;
            boolean success = checkAndFreezeCoupon(isFreeze, mallId, userId, message.getInfoId(), orderItem);
            if (!success) {
                return false;
            }
            OrderItemLog log = new OrderItemLog();
            log.setOrderId(orderItem.getOrderId());
            log.setOrderItemId(orderItem.getId());
            log.setOldCouponStatus(orderItem.getCouponStatus());
            log.setNewCouponStatus(CouponStatus.Normal.getCode());
            log.setVersion(orderItem.getVersion() + 1);
            orderItem.setCouponStatus(CouponStatus.Normal.getCode());
            success = updateOrderItem(orderItem, log);
            return success;
        } catch (Exception ex) {
            log.error("", ex);
            return false;
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    public boolean updateOrderItem(OrderItem orderItem, OrderItemLog orderItemLog) {
        try {
            orderItemLog.generateId();
            orderItemLog.setTime(LocalDateTime.now());
            return orderTransService.saveOrderItemAndLog(orderItemLog, orderItem);
        } catch (Exception ex) {
            log.error("", ex);
        }
        return false;
    }

    public boolean checkAndFreezeCoupon(boolean isFreeze, long mallId, long userId, String orderItemId, OrderItem orderItem) {
        try {
            orderItem = orderItemRepository.getOrderItem(orderItemId);
            if (orderItem.getCouponStatus() != CouponStatus.Unknow.getCode()) {
                return true;
            }
            return coupon2Service.freezeCouponV2(isFreeze, mallId, userId, orderItemId, userId, orderItem.getNickName(), false);
        } catch (Exception e) {
            return false;
        }
    }

    public RefundOrder getRefundOrder(String id) {
        return refundOrderRepository.getRefundOrder(id);
    }

    /**
     * 申请内部系统退款订单
     *
     * @param order        订单信息
     * @param refundReason 退款原因
     * @param payChannel   支付渠道
     * @return 退款订单结果
     */
    public ResponseModel<RefundOrder> applySystemRefundOrder(Order order, String refundReason, Integer payChannel) {
        // 参数校验
        if (StringUtils.isEmpty(refundReason))
            return new ResponseModel<>(CodeEnum.RefundReasonEmpty);
        if (refundReason.length() > 256)
            return new ResponseModel<>(CodeEnum.RefundReasonTooLong);

        // 订单校验
        if (order == null)
            return new ResponseModel<>(CodeEnum.OrderNotFound);
        if ((order.getSystemRefundStatus() == OrderRefundStatus.Auditing.getCode() || order.getSystemRefundStatus() == OrderRefundStatus.Refunded.getCode() || order.getSystemRefundStatus() == OrderRefundStatus.WaitRefund.getCode() || order.getSystemRefundStatus() == OrderRefundStatus.AuditSuccess.getCode()) && !StringUtils.isEmpty(order.getSystemRefundOrderId())) {
            RefundOrder data = getRefundOrder(order.getSystemRefundOrderId());
            if (data.getRefundFlow() == OrderRefundFlow.PayCenter.getCode())
                return createPayCenterRefundOrder(data);
            else
                return new ResponseModel<>(data);
        }
        if (order.getRefundAvailableTime().isAfter(TimeUtil.MinValue) && order.getRefundAvailableTime().isBefore(LocalDateTime.now()))
            return new ResponseModel<>(CodeEnum.RefundAvailableTimeExpire);

        // 订单详情校验
        List<OrderItem> orderItems = orderItemRepository.getOrderItemsByOrderId(order.getId());
        if (orderItems == null || orderItems.isEmpty())
            return new ResponseModel<>(CodeEnum.OrderItemNotFound);

        // 创建退款单
        if (payChannel != null && order.getPayChannel() == PayType.NoSelect.getCode())
            order.setPayChannel(payChannel);

        RefundOrder refundOrder = new RefundOrder();
        refundOrder.setRefundType(OrderRefundType.System.getCode());
        refundOrder.setApplyTime(LocalDateTime.now());
        refundOrder.setCash(order.getPayCash());
        refundOrder.populateOrderInfo(order);

        // 判断退款流程
        if (refundOrder.getCash().compareTo(BigDecimal.ZERO) > 0) {
            refundOrder.setRefundFlow(order.isPayOrderCreated() ? OrderRefundFlow.PayCenter.getCode() : OrderRefundFlow.TuanManual.getCode());
        } else {
            refundOrder.setRefundFlow(OrderRefundFlow.FullScore.getCode());
        }

        OrderRefundStatus refundStatus = OrderRefundStatus.Auditing;

        if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
            refundStatus = OrderRefundStatus.AuditSuccess;
        } else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
            refundStatus = OrderRefundStatus.Refunded;
        }

        refundOrder.setRefundTarget(OrderRefundTarget.PayChannel.getCode());
        refundOrder.setRefundStatus(refundStatus.getCode());
        refundOrder.setRefundReason(refundReason);
        if (refundStatus == OrderRefundStatus.AuditSuccess) {
            refundOrder.setAuditTime(LocalDateTime.now());
        }

        // 计算退积分
        if (order.getUsedScore() > 0 && order.getScoreStatus() == OrderResourceStatus.Consumed.getCode()) {
            refundOrder.setScore(BigDecimal.valueOf(order.getUsedScore()));
            // 退积分状态
            refundOrder.setScoreRefundStatus(OrderResourceStatus.Returning.getCode());
        } else {
            refundOrder.setScore(BigDecimal.ZERO);
            // 退积分状态
            refundOrder.setScoreRefundStatus(OrderResourceStatus.None.getCode());
        }

        String refundOrderId = IdBuilderUtil.createRefundOrderId(refundOrder.getId(), refundOrder.getUserId());
        refundOrder.setId(refundOrderId);
        List<RefundOrderItem> refundItemList = new ArrayList<>();
        List<OrderItemLog> logs = new ArrayList<>();

        for (OrderItem orderItem : orderItems) {
            RefundOrderItem refundOrderItem = new RefundOrderItem();
            refundOrderItem.setOrderItemId(orderItem.getId());
            refundOrderItem.setRefundOrderId(refundOrderId);
            refundOrderItem.setMallId(order.getMallId());
            refundItemList.add(refundOrderItem);

            OrderItemLog orderItemLog = new OrderItemLog(orderItem);
            orderItemLog.setOldRefundOrderId(orderItem.getRefundOrderId());
            orderItemLog.setNewRefundOrderId(refundOrderId);
            orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
            orderItemLog.setNewRefundStatus(refundStatus.getCode());
            logs.add(orderItemLog);

            orderItem.setRefundOrderId(refundOrderId);
            orderItem.setRefundStatus(refundStatus.getCode());
        }

        OrderItemLog orderLog = new OrderItemLog(order);
        orderLog.setOldRefundStatus(order.getSystemRefundStatus());
        orderLog.setNewRefundStatus(refundStatus.getCode());
        orderLog.setOldRefundOrderId(order.getSystemRefundOrderId());
        orderLog.setNewRefundOrderId(refundOrderId);
        if (order.getCashPayStatus() != MoneyPayStatus.Payed.getCode()) {
            orderLog.setOldCashPayStatus(order.getCashPayStatus());
            orderLog.setNewCashPayStatus(MoneyPayStatus.Payed.getCode());
        }
        logs.add(orderLog);

        order.setSystemRefundStatus(refundStatus.getCode());
        order.setSystemRefundOrderId(refundOrderId);
        order.setCashPayStatus(MoneyPayStatus.Payed.getCode());
        if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0 && order.getOrderStatus() == OrderStatus.Payed.getCode()) {
            order.setGroupStatus(GroupStatus.SpellFailed.getCode());
        }

        // 写入数据库
        boolean insertSuccess = orderTransService.insertSystemRefundOrder(refundOrder, order, refundItemList, orderItems, logs);
        if (insertSuccess) {
            if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
                // 退积分任务
                if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                    addReturnScoreTask(refundOrderId);
                }
                return createPayCenterRefundOrder(refundOrder);
            } else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                // 退积分任务
                if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                    addReturnScoreTask(refundOrderId);
                }
                return new ResponseModel<>(refundOrder);
            } else {
                return new ResponseModel<>(refundOrder);
            }
        }
        return new ResponseModel<>(CodeEnum.FAIL);
    }

    /**
     * 创建支付中心退款单
     *
     * @param refundOrder 退款订单
     * @return 退款订单结果
     */
    private ResponseModel<RefundOrder> createPayCenterRefundOrder(RefundOrder refundOrder) {
        if (!StringUtils.isEmpty(refundOrder.getRefundNumber()))
            return new ResponseModel<>(refundOrder);
        ResponseModel<RefundResponse> commitRes = commitRefund(refundOrder);
        if (commitRes.getCode() != CodeEnum.SUCCESS.getCode()) {
            return new ResponseModel<>(commitRes.getCode(), commitRes.getMessage(), refundOrder);
        }
        RefundOrderLog log = new RefundOrderLog(refundOrder);
        log.setContent("create paycenter refundorder");
        boolean success = orderTransService.updateRefundOrder(refundOrder, log, null, null, null);
        if (success)
            return new ResponseModel<>(refundOrder);
        else
            return new ResponseModel<>(CodeEnum.FAIL, refundOrder);
    }

    private ResponseModel<RefundResponse> commitRefund(RefundOrder refundOrder) {
        RefundRequest request = new RefundRequest();
        request.setRefundNo(refundOrder.getId());
        request.setOrderNo(refundOrder.getOrderId());
        request.setAmount(refundOrder.getCash());
        request.setRefundDes(refundOrder.getRefundReason());
        request.setOperatorUserId(1L);
        request.setOperatorName("团购系统");
        return payCenterApiClient.refund(request);
    }

    /**
     * 添加退积分task
     *
     * @param refundOrderId 退款订单ID
     * @return 是否添加成功
     */
    private boolean addReturnScoreTask(String refundOrderId) {
        try {
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.ReturnScoreTaskKey);
            taskInfo.setId(refundOrderId);
            taskInfo.setIsNeedGuid(true);
            return taskCenter.createTask(taskInfo);
        } catch (Exception ex) {
            log.info("添加退积分任务异常:{}", ex.getMessage());
        }
        return false;
    }

    /**
     * 调用退积分接口
     */
    private boolean commitReturnScore(RefundOrder refundOrder) {
        boolean isDeductScore = false;

        Integer[] allowRefundStatus = {OrderResourceStatus.ReturnFailed.getCode(), OrderResourceStatus.Returning.getCode(), OrderResourceStatus.WaitReturn.getCode(), OrderResourceStatus.None.getCode()};
        if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
            if (refundOrder.getScoreRefundStatus() == OrderResourceStatus.Returned.getCode()) {
                isDeductScore = true;
            } else if (Arrays.asList(allowRefundStatus).contains(refundOrder.getScoreRefundStatus())) {
                int i = 0;
                do {
                    i++;
                    try {
                        BonusPostRequest bonusRequest = new BonusPostRequest();
                        bonusRequest.setMallId(refundOrder.getMallId());
                        bonusRequest.setBonus(refundOrder.getScore().doubleValue());
                        bonusRequest.setUserId(refundOrder.getUserId());
                        bonusRequest.setBonusAction(BonusAction.Groupon_Redu_Return.getCode());
                        bonusRequest.setBonusTime(LocalDateTime.now());
                        bonusRequest.setRefId(refundOrder.getId());
                        bonusRequest.setReason("积分抵团购退还");

                        //退还积分接口
                        ResultVO<BonusPostCModel> bonusResponse = userApiClient.modifyVipBonus(bonusRequest);
                        if (bonusResponse.code == CodeClientEnum.Success.getCode() || bonusResponse.code == CodeClientEnum.RepeatSubmit.getCode()) {
                            isDeductScore = true;
                            break;
                        }
                    } catch (Exception ignore) {
                    }
                } while (i < 2);
            }
        }
        return isDeductScore;
    }

    private void addTuanRefundMQ(RefundOrder refundOrder) {
        try {
            TuanRefundInfoItem refundMqItem = new TuanRefundInfoItem();
            refundMqItem.setMallID(refundOrder.getMallId());
            refundMqItem.setUserID(refundOrder.getUserId());
            refundMqItem.setRefundOrderNo(refundOrder.getId());
            refundMqItem.setRefundTime(refundOrder.getRefundTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            refundMqItem.setOrderNo(refundOrder.getOrderId());

            Order order = orderRepository.getOrder(refundOrder.getOrderId());
            if (order != null) {
                refundMqItem.setPayTime(order.getPayTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
            TuanOffer tuan = tuanRep.getById(refundOrder.getTuanId());
            if (tuan != null && tuan.getId() > 0) {
                refundMqItem.setTuanType(tuan.getType());
                refundMqItem.setTuanID(tuan.getId());
                refundMqItem.setTuanName(tuan.getName());
            }
            refundMqItem.setAmount(refundOrder.getCash());
            refundMqItem.setScore(refundOrder.getScore());
            refundMqItem.setQuantity((int) refundOrderItemRepository.getRefundOrderItemCountByRefundOrderId(refundOrder.getId()));
            refundMqItem.setCanRefundQuantity((int) orderItemRepository.getOrderItemsCountByOrderId(refundOrder.getOrderId()));

            mqSendService.sendMessage(MqConstant.TUAN_REFUND_EXCHANGE, MqConstant.TUAN_REFUND_ROUTE_KEY, refundMqItem);

            TuanRefundMQRecord record = new TuanRefundMQRecord();
            record.setMallId(refundOrder.getMallId());
            record.setRefundID(refundOrder.getId());
            record.setRefundJson(JSONUtil.toJsonStr(refundMqItem));
            tuanRefundMQRecordRepository.insert(record);

        } catch (Exception ex) {
            log.info("增加退款成功入MQ失败:{}", ex.getMessage());
        }
    }

    /**
     * 根据券使用状态获取团购券的状态
     */
    private TuanCouponUseStatus getTuanCouponUseStatus(int useCouponState) {
        return switch (CommonEnum.getEnum(useCouponState, TuanCouponUseStatus.class)) {
            case Expire -> TuanCouponUseStatus.Expire;
            case Used -> TuanCouponUseStatus.Used;
            case Abandoned -> TuanCouponUseStatus.Abandoned;
            case GroupbuyCancel -> TuanCouponUseStatus.GroupbuyCancel;
            default -> TuanCouponUseStatus.Normal;
        };
    }

    /**
     * 获取团购分账
     */
    private TuanShareStatus getTuanShareStatus(int useCouponState, TuanOffer tuan, OrderItem orderItem, List<TuanShareDetail> orderItemShareDetailLsit) {
        TuanShareStatus status;

        switch (CommonEnum.getEnum(useCouponState, UseCouponState.class)) {
            case Expire, Abandoned, GroupbuyCancel:
                status = TuanShareStatus.NotNeedShare;
                break;
            case Normal:
                if (orderItem != null && (orderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode() || orderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode())) {
                    status = TuanShareStatus.NotNeedShare;
                } else {
                    status = TuanShareStatus.Waiting;
                }
                break;
            default:
                status = TuanShareStatus.Waiting;
                break;
        }
        return status;
    }
}
