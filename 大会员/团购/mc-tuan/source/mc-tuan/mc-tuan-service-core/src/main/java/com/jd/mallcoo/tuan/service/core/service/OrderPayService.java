package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.tuan.service.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItemLog;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeUnit;

@Service
public class OrderPayService {

    private final static Logger log = LoggerFactory.getLogger(OrderPayService.class);

    @Autowired
    private TaskCenter taskCenter;

    @Autowired
    private RedissonClient redissonClient;

    @Autowired
    private OrderRepository orderRepository;

    @Autowired
    private OrderRefundService orderRefundService;

    @Autowired
    private OrderItemRepository orderItemRepository;

    @Autowired
    private OrderTransService orderTransService;

    @Autowired
    private TuanService tuanService;

    /**
     * 支付成功回调
     *
     * @param channel   支付渠道
     * @param orderId   订单号
     * @param payNumber 第三方支付单号
     * @param fee       支付金额
     * @param payTime   支付时间
     * @return 回调结果
     */
    public ResponseModel<Void> paySuccessCallback(int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        log.info("PaySuccessCallback called, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{}", channel, orderId, payNumber, fee, payTime);
        ResponseModel<Void> res = checkPayCallbackArg(channel, orderId, payNumber, fee, payTime);
        if (res != null) {
            return res;
        }
        int tried = 0;
        boolean success;
        do {
            tried++;
            success = addPayCallbackTaskAsync(channel, orderId, payNumber, fee, payTime);
            log.info("PaySuccessCallback add task:{}, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{}", success, channel, orderId, payNumber, fee, payTime);
            if (tried > 2) {
                break;
            }
            if (!success) {
                try {
                    Thread.sleep(100);
                } catch (InterruptedException e) {
                    Thread.currentThread().interrupt();
                }
            }
        } while (!success);

        if (success) {
            return new ResponseModel<>();
        }
        return onPayCallback(channel, orderId, payNumber, fee, payTime);
    }

    public ResponseModel<Void> paySuccessCallbackForPayCenter(int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        return onPayCallback(channel, orderId, payNumber, fee, payTime);
    }


    private ResponseModel<Void> onPayCallback(int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        log.debug("OnPayCallback called, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{}", channel, orderId, payNumber, fee, payTime.toString());
        ResponseModel<Void> checkRes = checkPayCallbackArg(channel, orderId, payNumber, fee, payTime);
        if (checkRes != null) {
            return checkRes;
        }
        Integer code = CodeEnum.SUCCESS.getCode();
        RLock lock = redissonClient.getLock("lock_" + orderId);
        try {
            if (!lock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }

            Order order = orderRepository.getOrder(orderId);
            if (order == null) {
                log.error("OnPayCallback order null, fee:{}, orderId:{}, payNumber:{}", fee, orderId, payNumber);
                code = CodeEnum.SUCCESS.getCode();
            } else {
                OrderStatus anEnum = CommonEnum.getEnum(order.getOrderStatus(), OrderStatus.class);
                switch (anEnum) {
                    case Created:
                        code = orderPayed(order, channel, orderId, payNumber, fee, payTime);
                        break;
                    case Init:
                    case Expire:
                    case GroupExpire:
                    case UserCanceled:
                        log.info("异常支付成功, orderId:{}, orderStatus:{}, payNumber:{}, payTime:{}, channel:{}, fee:{}", order.getId(), order.getOrderStatus(), payNumber, payTime, channel, fee);
                        ResponseModel<RefundOrder> refundRes = orderRefundService.applySystemRefundOrder(order, "异常支付，订单状态为" + anEnum.getDesc(), channel);
                        code = refundRes.getCode();
                        break;
                    case Payed:
                        boolean isAllPayed = false;
                        if (order.getUsedScore() > 0) {
                            if (order.getScoreStatus() == OrderResourceStatus.Consumed.getCode()) {
                                isAllPayed = true;
                            }
                        } else {
                            isAllPayed = true;
                        }
                        if (isAllPayed) {
                            if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
                                addOfferedGroupSucceedTask(order);
                            } else {
                                boolean addTaskSuccess = addDeliveryCouponTask(order);
                                try {
                                    addAutoMatetask(order);
                                } catch (Exception ex) {
                                    log.info("新增新天地自动化营销任务异常:{}", ex.getMessage());
                                }
                                if (!addTaskSuccess) {
                                    code = CodeEnum.AddTaskFailed.getCode();
                                }
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
            log.debug("OnPayCallback result, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{}, code:{}", channel, orderId, payNumber, fee, payTime, code);
            return new ResponseModel<>(code);
        } catch (Exception ex) {
            log.error("OnPayCallback exception, channel:{}, orderId:{}, payNumber:{}, fee:{}, payTime:{} {}", channel, orderId, payNumber, fee, payTime, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    private Integer orderPayed(Order order, int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        if (order.getPayCash().compareTo(fee) != 0) {
            log.error("OrderPayedAsync fee invalid, order.PayCash:{}, fee:{}, orderId:{}, payNumber:{}", order.getPayCash(), fee, orderId, payNumber);
            return CodeEnum.SUCCESS.getCode();
        }
        List<OrderItem> items = orderItemRepository.getOrderItemsByOrderId(order.getId());
        if (items == null || items.isEmpty()) {
            log.error("OrderPayedAsync order items not found, orderId:{}, payNumber:{}", orderId, payNumber);
            return CodeEnum.SUCCESS.getCode();
        }
        boolean writeDbSuccess = false;
        boolean isGroupOrder = false;
        if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
            isGroupOrder = true;
        }
        OrderItemLog orderLog = new OrderItemLog();
        boolean isMixedPay = false;
        if (order.getUsedScore() > 0) {
            isMixedPay = true;
            orderLog.setOldOrderStatus(order.getOrderStatus());
            orderLog.setNewOrderStatus(OrderStatus.Paying.getCode());
            order.setOrderStatus(OrderStatus.Paying.getCode());
        } else {
            orderLog.setOldOrderStatus(order.getOrderStatus());
            orderLog.setNewOrderStatus(OrderStatus.Payed.getCode());
            order.setOrderStatus(OrderStatus.Payed.getCode());
            order.setSendCouponStatus(SendCouponStatus.Delivering.getCode());
        }
        String payInfo = String.format("OrderPayed,channel:%s,number:%s,fee:%s,time:%s", channel, payNumber, fee, payTime);

        orderLog.setOrderId(order.getId());
        orderLog.setOldCashPayStatus(order.getCashPayStatus());
        orderLog.setNewCashPayStatus(MoneyPayStatus.Payed.getCode());
        orderLog.setOldPayNumber(order.getPayNumber());
        orderLog.setNewPayNumber(payNumber);
        orderLog.setVersion(order.getVersion() + 1);
        orderLog.setContent(payInfo);
        order.setCashPayStatus(MoneyPayStatus.Payed.getCode());
        order.setPayNumber(payNumber);
        order.setPayTime(payTime);
        order.setPayChannel(channel);

        List<OrderItemLog> logs = new ArrayList<>(items.size() + 1);
        logs.add(orderLog);
        for (OrderItem item : items) {
            OrderItemLog itemLog = new OrderItemLog();
            if (isMixedPay) {
                itemLog.setOldOrderStatus(item.getOrderStatus());
                itemLog.setNewOrderStatus(OrderStatus.Paying.getCode());
                item.setOrderStatus(OrderStatus.Paying.getCode());
            } else {
                itemLog.setOldOrderStatus(item.getOrderStatus());
                itemLog.setNewOrderStatus(OrderStatus.Payed.getCode());
                item.setOrderStatus(OrderStatus.Payed.getCode());
            }
            itemLog.setOrderId(order.getId());
            itemLog.setOrderItemId(item.getId());
            itemLog.setOldCashPayStatus(item.getCashPayStatus());
            itemLog.setNewCashPayStatus(MoneyPayStatus.Payed.getCode());
            itemLog.setOldPayNumber(item.getOrderPayNumber());
            itemLog.setNewPayNumber(payNumber);
            itemLog.setVersion(item.getVersion() + 1);
            itemLog.setContent(payInfo);
            logs.add(itemLog);
            item.setCashPayStatus(MoneyPayStatus.Payed.getCode());
            item.setScoreStatus(item.getItemScore().compareTo(BigDecimal.ZERO) > 0 ? OrderResourceStatus.WaitConsume.getCode() : OrderResourceStatus.None.getCode());
            item.setOrderPayNumber(payNumber);
            item.setPayTime(payTime);
            item.setPayChannel(channel);
        }
        writeDbSuccess = orderTransService.updateOrder(order, items, logs);
        if (!writeDbSuccess) {
            return CodeEnum.FAIL.getCode();
        }
        if (isMixedPay) {
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.DeductScoreTaskKey);
            taskInfo.setId(order.getId());
            taskCenter.createTask(taskInfo);
        }
        boolean success = false;
        if (!isMixedPay) {
            tuanService.increTuanSaled(order.getTuanId(), order.getBuyCount());

            if (isGroupOrder) {
                success = addOfferedGroupSucceedTask(order);
                if (!success) {
                    return CodeEnum.AddOfferedGroupTaskFailed.getCode();
                }
            } else {
                success = addDeliveryCouponTask(order);
                try {
                    addAutoMatetask(order);
                } catch (Exception ex) {
                    log.info("新增新天地自动化营销任务异常:{}", ex.getMessage());
                }
            }
        }
        int code = CodeEnum.SUCCESS.getCode();
        if (!success) {
            code = CodeEnum.AddDeliveryCouponTaskFailed.getCode();
        }
        return code;
    }

    private ResponseModel<Void> checkPayCallbackArg(int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        if (payTime == null) {
            return new ResponseModel<>(CodeEnum.PayTimeEmpty);
        }
        if (channel == PayType.NoSelect.getCode()) {
            return new ResponseModel<>(CodeEnum.ChannelEmpty);
        }
        if (StringUtils.isEmpty(orderId)) {
            return new ResponseModel<>(CodeEnum.OrderIdEmpty);
        }
        if (StringUtils.isEmpty(payNumber)) {
            return new ResponseModel<>(CodeEnum.PayNumberEmpty);
        }
        if (fee.compareTo(BigDecimal.ZERO) <= 0) {
            return new ResponseModel<>(CodeEnum.FeeInvalid);
        }
        return null;
    }

    private boolean addPayCallbackTaskAsync(int channel, String orderId, String payNumber, BigDecimal fee, LocalDateTime payTime) {
        Map<String, Object> context = new HashMap<>();
        context.put("channel", channel);
        context.put("orderId", orderId);
        context.put("payNumber", payNumber);
        context.put("fee", fee);
        context.put("payTime", payTime.toString());

        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.PayCallbackTaskKey);
        taskInfo.setId(channel + payNumber);
        taskInfo.setContext(context);

        return taskCenter.createTask(taskInfo);
    }

    /**
     * 添加拼团订单业务处理逻辑
     *
     * @param order 订单信息
     * @return 是否添加成功
     */
    private boolean addOfferedGroupSucceedTask(Order order) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.OfferedGroupSucceedTaskKey);
        taskInfo.setId(order.getId());
        return taskCenter.createTask(taskInfo);
    }

    private boolean addDeliveryCouponTask(Order order) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.DeliveryCouponTaskKey);
        taskInfo.setId(order.getId());
        return taskCenter.createTask(taskInfo);
    }

    /**
     * 添加自动化营销任务
     * @param order 订单信息
     * @return 是否添加成功
     */
    boolean addAutoMatetask(Order order) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.AutomatemarketTaskKey);
        taskInfo.setId(order.getId());
        return taskCenter.createTask(taskInfo);
    }
}
