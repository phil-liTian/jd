package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.core.client.MallApiClient;
import com.jd.mallcoo.tuan.api.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.api.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.api.core.repository.mysql.RefundOrderItemRepository;
import com.jd.mallcoo.tuan.api.core.repository.mysql.RefundOrderRepository;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.utils.IdBuilderUtil;
import com.jd.mallcoo.tuan.common.utils.ResponseUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class OrderRefundService {

    private static final Logger logger = LoggerFactory.getLogger(OrderRefundService.class);

    @Autowired
    private RefundOrderRepository refundOrderRepository;
    @Autowired
    private RefundOrderItemRepository refundOrderItemRepository;
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private OrderTransService orderTransService;
    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private OrderCommonService orderCommonService;
    @Autowired
    private MallApiClient mallApiClient;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private Coupon2Service coupon2Service;

    public RefundOrder getRefundOrder(String id) {
        return refundOrderRepository.getRefundOrder(id);
    }

    public List<RefundOrderItem> getRefundOrderItemListByRefundOrderId(String id) {
        return refundOrderItemRepository.getRefundOrderItemListByRefundOrderId(id);
    }

    public ResultVO<RefundOrder> applyRefundOrderItem(long mallId, long userId, String orderId, int refundNum, String refundReason, OrderRefundStatus status) {
        List<OrderItem> selectedRefundOrderItemList = new ArrayList<>();
        try {
            // 参数校验
            if (mallId <= 0) {
                return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
            }
            if (userId <= 0) {
                return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
            }
            if (StringUtils.isEmpty(orderId)) {
                return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
            }
            // 退款数量大于0
            if (refundNum <= 0) {
                return ResultVOUtil.fail(CodeEnum.RefundNumLargerZero);
            }
            if (StringUtils.isBlank(refundReason)) {
                return ResultVOUtil.fail(CodeEnum.RefundReasonEmpty);
            }
            if (refundReason.length() > 200) {
                return ResultVOUtil.fail(CodeEnum.RefundReasonTooLong);
            }
            // 订单校验
            Order order = orderRepository.getOrder(orderId);
            if (order == null) {
                return ResultVOUtil.fail(CodeEnum.OrderNotFound);
            }
            List<OrderItem> orderItems = orderCommonService.getOrderItems(orderId);
            if (orderItems == null || orderItems.isEmpty()) {
                return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);
            }
            if (order.getOrderStatus() != OrderStatus.Payed.getCode()) {
                return ResultVOUtil.fail(CodeEnum.OrderNotPayed);
            }
            if (order.getUserId() != userId) {
                return ResultVOUtil.fail(CodeEnum.UserIdError);
            }
            if (order.getRefundAvailableTime().isAfter(TimeUtil.MinValue) && order.getRefundAvailableTime().isBefore(LocalDateTime.now())) {
                return ResultVOUtil.fail(CodeEnum.RefundAvailableTimeExpire);
            }
            var malEn = mallApiClient.getMallInfo(new GetMallInfoRequest(order.getMallId()));
            if (!ResponseUtil.isSuccess(malEn) || malEn.data.getMallID() != order.getMallId()) {
                return ResultVOUtil.fail(1406, "查询商场不存在");
            }
            // 分页获取所有订单项对应的券数据
            int pageSize = 10;
            // 获取团购商品
            List<String> orderItemIds = orderItems.stream().map(OrderItem::getId).collect(Collectors.toList());
            List<OrderGoodsInfo> orderGoodsList = orderCommonService.getOrderGoodsInfosByOrderItemIds(orderItemIds);
            if (orderGoodsList == null || orderGoodsList.isEmpty()) {
                return ResultVOUtil.fail(CodeEnum.NoGoodsInfos);
            }
            int total = orderItemIds.size();
            int curPage = 1;
            int totalPage;
            if (total % pageSize == 0) {
                totalPage = total / pageSize;
            } else {
                totalPage = (total / pageSize) + 1;
            }
            Map<String, List<GetCouponListByBusinessIDsOut>> allCoupons = new HashMap<>();
            while (curPage <= totalPage) {
                Map<String, List<GetCouponListByBusinessIDsOut>> coupons = coupon2Service.getCouponList(order.getMallId(), userId, orderItemIds.stream().skip((long) pageSize * (curPage - 1)).limit(pageSize).collect(Collectors.toList()));
                if (coupons != null && !coupons.isEmpty()) {
                    allCoupons.putAll(coupons);
                }
                curPage++;
            }
            // 先获取所有可退的订单项
            List<OrderItem> canSelectedRefundOrderItemList = new ArrayList<>();
            for (OrderItem item : orderItems) {
                if (!allCoupons.containsKey(item.getId())) continue;
                // 找到订单项下边的所有券列表
                List<GetCouponListByBusinessIDsOut> couponList = allCoupons.get(item.getId());
                if (couponList == null || couponList.isEmpty()) continue;
                boolean isRefund = (item.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode() ||
                        item.getRefundStatus() == OrderRefundStatus.RefundApplying.getCode());
                boolean isAllNormal = couponList.stream().allMatch(x -> (x.getUseState() == UseCouponState.Normal.getCode() || x.getUseState() == UseCouponState.Expire.getCode()) && x.getState() == CouponStatusEnum.NORMAL.getCode());
                List<OrderGoodsInfo> orderItemGoods = orderGoodsList.stream().filter(p -> p.getOrderItemId().equals(item.getId())).toList();
                if (!isRefund && isAllNormal && !orderItemGoods.isEmpty() && couponList.size() == orderItemGoods.size()) {
                    canSelectedRefundOrderItemList.add(item);
                }
            }
            // 获取指定个数的订单项进行退款
            if (canSelectedRefundOrderItemList.size() < refundNum) {
                // 可退款数量不足
                return ResultVOUtil.fail(CodeEnum.RefundNumNotEnough);
            } else {
                selectedRefundOrderItemList = canSelectedRefundOrderItemList.stream().skip(0).limit(refundNum).toList();
            }
            // 创建退款单
            OrderItem firstOrderItem = selectedRefundOrderItemList.get(0);
            RefundOrder refundOrder = new RefundOrder();
            refundOrder.setRefundType(OrderRefundType.User.getCode());
            refundOrder.setApplyTime(LocalDateTime.now());
            refundOrder.setCash(selectedRefundOrderItemList.stream().map(OrderItem::getItemCash).reduce(BigDecimal.ZERO, BigDecimal::add));
            refundOrder.setRefundTarget(OrderRefundTarget.PayChannel.getCode());
            refundOrder.setRefundStatus(status.getCode());
            refundOrder.setRefundReason(refundReason);
            // 计算退还积分
            BigDecimal waitReturnScore = order.getUsedScore() > 0 ? selectedRefundOrderItemList.stream().map(OrderItem::getItemScore).reduce(BigDecimal.ZERO, BigDecimal::add) : BigDecimal.ZERO;
            if (waitReturnScore.compareTo(BigDecimal.ZERO) > 0) {
                refundOrder.setScore(waitReturnScore);
                refundOrder.setScoreRefundStatus(OrderResourceStatus.WaitReturn.getCode());
            }
            refundOrder.populateOrderInfo(order);
            if (refundOrder.getCash().compareTo(BigDecimal.ZERO) > 0) {
                refundOrder.setRefundFlow(order.isPayOrderCreated() ? OrderRefundFlow.PayCenter.getCode() : OrderRefundFlow.TuanManual.getCode());
            } else {
                refundOrder.setRefundFlow(OrderRefundFlow.FullScore.getCode());
            }
            String refundOrderId = IdBuilderUtil.createRefundOrderId(refundOrder.getId(), refundOrder.getUserId());
            refundOrder.setId(refundOrderId);
            List<RefundOrderItem> refundOrderItemList = new ArrayList<>();
            List<OrderItemLog> orderItemLogList = new ArrayList<>();
            List<OrderItem> updateOrderItemList = new ArrayList<>();
            for (String orderItemID : selectedRefundOrderItemList.stream().map(OrderItem::getId).toList()) {
                RefundOrderItem refundOrderItem = new RefundOrderItem();
                refundOrderItem.setOrderItemId(orderItemID);
                refundOrderItem.setRefundOrderId(refundOrderId);
                refundOrderItem.setMallId(mallId);
                refundOrderItemList.add(refundOrderItem);
                OrderItem updateOrderItem = selectedRefundOrderItemList.stream().filter(x -> x.getId().equals(orderItemID)).findFirst().orElse(null);
                if (updateOrderItem == null) continue;
                OrderItemLog orderItemLog = new OrderItemLog();
                orderItemLog.setOrderId(order.getId());
                orderItemLog.setOrderItemId(orderItemID);
                orderItemLog.setOldRefundOrderId(updateOrderItem.getRefundOrderId());
                orderItemLog.setNewRefundOrderId(refundOrderId);
                orderItemLog.setOldRefundStatus(updateOrderItem.getRefundStatus());
                orderItemLog.setNewRefundStatus(status.getCode());
                orderItemLog.setVersion(updateOrderItem.getVersion() + 1);
                if (updateOrderItem.getItemScore().compareTo(BigDecimal.ZERO) > 0) {
                    orderItemLog.setOldScoreStatus(updateOrderItem.getScoreStatus());
                    orderItemLog.setNewScoreStatus(OrderResourceStatus.WaitReturn.getCode());
                    updateOrderItem.setScoreStatus(OrderResourceStatus.WaitReturn.getCode());
                }
                orderItemLogList.add(orderItemLog);
                updateOrderItem.setRefundOrderId(refundOrderId);
                updateOrderItem.setRefundStatus(status.getCode());
                // 把卡券状态改为未知
                updateOrderItem.setCouponStatus(CouponStatus.Unknow.getCode());
                updateOrderItemList.add(updateOrderItem);
            }
            boolean insertSuccess = insertRefundOrder(refundOrder, refundOrderItemList, updateOrderItemList, orderItemLogList);
            if (insertSuccess) {
                // 添加冻结卡券Task
                try {
                    addRefundFreezeCouponTask(mallId, userId, orderId, refundNum, refundReason, refundOrderId);
                } catch (Exception ex) {
                    return ResultVOUtil.fail(CodeEnum.FreezeCouponFailed);
                }
                return ResultVOUtil.success(refundOrder);
            } else {
                return ResultVOUtil.fail(CodeEnum.FAIL);
            }
        } catch (Exception ex) {
            logger.error("CreateRefundOrderAsync exception, mallId:{}, userId:{}, orderId:{}, orderItemId:{}, refundReason:{} {}", mallId, userId, orderId, selectedRefundOrderItemList.stream().map(OrderItem::getId).collect(Collectors.toList()), refundReason, ex);
            throw ex;
        }
    }

    public ResultVO<Integer> resetApply(long mallId, long userId, String orderId, String refundOrderId) {
        if (StringUtils.isEmpty(orderId)) {
            return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
        }
        List<OrderItem> orderItems = orderItemRepository.getOrderItemsByRefundOrderId(orderId, refundOrderId);
        if (orderItems == null || orderItems.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);
        }
        for (OrderItem orderItem : orderItems) {
            boolean unfreezeSuccess = coupon2Service.freezeCouponV2(false, mallId, userId, orderItem.getId(), userId, orderItem.getNickName(), false);
            if (!unfreezeSuccess) {
                return ResultVOUtil.fail(CodeEnum.UnFreezeCouponFailed);
            }
            OrderItemLog orderItemLog = new OrderItemLog(orderItem);
            orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
            orderItemLog.setNewRefundStatus(OrderRefundStatus.None.getCode());
            orderItem.setRefundStatus(OrderRefundStatus.None.getCode());
            if (!updateOrderItem(orderItem, orderItemLog)) {
                logger.error("重置退款申请失败, orderItemId:{}, userId:{}", orderItem.getId(), userId);
                return ResultVOUtil.fail(CodeEnum.FAIL);
            }
        }
        return ResultVOUtil.success();
    }

    /**
     * 取消退款
     */
    public ResultVO<Integer> cancelRefundOrderItem(long mallId, long userId, String orderItemId) {
        // 参数校验
        if (mallId <= 0) {
            return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
        }
        if (userId <= 0) {
            return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
        }
        if (StringUtils.isEmpty(orderItemId)) {
            return ResultVOUtil.fail(CodeEnum.OrderItemIdEmpty);
        }
        // 订单详情校验
        OrderItem orderItem = orderItemRepository.getById(orderItemId);
        if (orderItem == null) {
            return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);
        }
        if (orderItem.getMallId() != mallId) {
            return ResultVOUtil.fail(CodeEnum.ErrorMall);
        }
        if (orderItem.getUserId() != userId) {
            return ResultVOUtil.fail(CodeEnum.UserIdError);
        }
        if (orderItem.getRefundStatus() != OrderRefundStatus.Auditing.getCode()) {
            return ResultVOUtil.fail(CodeEnum.RefundOrderNotAuditing);
        }
        String refundOrderId = orderItem.getRefundOrderId();
        if (StringUtils.isEmpty(refundOrderId)) {
            return ResultVOUtil.fail(CodeEnum.RefundOrderIdEmpty);
        }
        // 退款单校验
        RefundOrder refundOrder = refundOrderRepository.getRefundOrder(refundOrderId);
        if (refundOrder == null) {
            return ResultVOUtil.fail(CodeEnum.RefundOrderNotFound);
        }
        // 解冻卡券
        if (orderItem.getCouponStatus() == CouponStatus.Unknow.getCode()) {
            return ResultVOUtil.fail(CodeEnum.CouponStatusUnknow);
        }
        try {
            boolean unfreezeSuccess = coupon2Service.freezeCouponV2(false, mallId, userId, orderItemId, userId, orderItem.getNickName(), false);
            if (!unfreezeSuccess) {
                return ResultVOUtil.fail(CodeEnum.UnFreezeCouponFailed);
            }
        } catch (Exception ex) {
            OrderItemLog log = new OrderItemLog(orderItem);
            log.setOldCouponStatus(orderItem.getCouponStatus());
            log.setNewCouponStatus(CouponStatus.Unknow.getCode());
            String msg = String.format("解冻卡券异常，%s", ex.getMessage());
            if (msg.length() > 200) {
                msg = msg.substring(0, 200);
            }
            log.setContent(msg);
            orderItem.setCouponStatus(CouponStatus.Unknow.getCode());
            if (!updateOrderItem(orderItem, log)) {
                logger.error("更新订单详情卡券状态失败, orderItemId:{}, userId:{}, 解冻卡券异常, {}", orderItemId, userId, ex);
            } else {
                addFreezeCouponTask(true, mallId, userId, orderItemId);
            }
            return ResultVOUtil.fail(CodeEnum.UnFreezeCouponFailed);
        }
        // 更新状态
        OrderItemLog orderItemLog = new OrderItemLog(orderItem);
        orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
        orderItemLog.setNewRefundStatus(OrderRefundStatus.UserCancel.getCode());
        orderItem.setRefundStatus(OrderRefundStatus.UserCancel.getCode());

        RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
        refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());
        refundOrderLog.setNewOrderRefundStatus(OrderRefundStatus.UserCancel.getCode());

        refundOrder.setRefundStatus(OrderRefundStatus.UserCancel.getCode());
        refundOrder.setUserCancelTime(LocalDateTime.now());
        // 写入数据库
        boolean updateSuccess = cancelRefundOrder(refundOrder, orderItem, refundOrderLog, orderItemLog);
        if (updateSuccess) {
            return ResultVOUtil.success();
        } else {
            return ResultVOUtil.fail(CodeEnum.FAIL);
        }
    }

    /**
     * 根据订单号获取退款单
     */
    public List<RefundOrder> getRefundOrderByMallIdOrderId(String orderId, long mallId) {
        return refundOrderRepository.getRefundOrderByMallIdOrderId(orderId, mallId);
    }

    /**
     * 团购退款，添加冻结卡券任务
     */
    private boolean addRefundFreezeCouponTask(long mallId, long userId, String orderItemId, int refundNum, String refundReason, String refundOrderId) {
        Map<String, Object> context = new HashMap<>();
        context.put("mallId", mallId);
        context.put("userId", userId);
        context.put("refundNum", refundNum);
        context.put("refundReason", refundReason);
        context.put("refundOrderId", refundOrderId);

        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RefundFreezeCouponTaskKey);
        taskInfo.setId(orderItemId);
        taskInfo.setIsNeedGuid(true);
        taskInfo.setContext(context);

        return taskCenter.createTask(taskInfo);
    }

    private boolean addFreezeCouponTask(boolean isFreeze, long mallId, long userId, String orderItemId) {
        TaskInfo task = new TaskInfo();
        task.setId(orderItemId);
        if (isFreeze) {
            task.setKey(TaskConstant.FreezeCouponTaskKey);
        } else {
            task.setKey(TaskConstant.UnFreezeCouponTaskKey);
        }
        task.setContext(new HashMap<>());
        task.getContext().put("mallId", mallId);
        task.getContext().put("userId", userId);
        return taskCenter.createTask(task);
    }

    private boolean insertRefundOrder(RefundOrder refundOrder, List<RefundOrderItem> refundOrderItems, List<OrderItem> orderItems, List<OrderItemLog> orderItemLogs) {
        try {
            for (OrderItemLog orderItemLog : orderItemLogs) {
                orderItemLog.generateId();
                orderItemLog.setTime(LocalDateTime.now());
            }
            return orderTransService.updateRefundOrder(refundOrder, refundOrderItems, orderItemLogs, orderItems);
        } catch (Exception ex) {
            logger.error("", ex);
        }
        return false;
    }

    private boolean updateOrderItem(OrderItem orderItem, OrderItemLog orderItemLog) {
        try {
            orderItemLog.generateId();
            orderItemLog.setTime(LocalDateTime.now());
            return orderTransService.saveOrderItemAndLog(orderItemLog, orderItem);
        } catch (Exception ex) {
            logger.error("", ex);
        }
        return false;
    }

    private boolean cancelRefundOrder(RefundOrder refundOrder, OrderItem orderItem, RefundOrderLog refundOrderLog, OrderItemLog orderItemLog) {
        try {
            orderItemLog.generateId();
            orderItemLog.setTime(LocalDateTime.now());

            refundOrderLog.generateId();
            refundOrderLog.setCreateTime(LocalDateTime.now());
            return orderTransService.refundSuccessSingleUpdate(orderItem, orderItemLog, refundOrder, refundOrderLog);
        } catch (Exception ex) {
            logger.error(ex.getMessage(), ex);
            return false;
        }
    }
}
