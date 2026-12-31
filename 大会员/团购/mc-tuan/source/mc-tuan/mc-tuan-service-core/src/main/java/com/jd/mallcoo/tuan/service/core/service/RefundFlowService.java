package com.jd.mallcoo.tuan.service.core.service;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.tuan.service.contract.dto.TuanRefundInfoItem;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRefundMQRecordRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.RefundOrderItemRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.RefundOrderRepository;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
import com.jd.mallcoo.tuan.common.enums.OrderRefundType;
import com.jd.mallcoo.tuan.common.mq.MqConstant;
import com.jd.mallcoo.tuan.common.mq.MqSendService;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.TuanRefundMQRecord;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import io.reactivex.rxjava3.functions.Function6;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Service
public class RefundFlowService {

    private static final Logger log = LoggerFactory.getLogger(RefundFlowService.class);

    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private RefundOrderRepository refundOrderRepository;
    @Autowired
    private RefundOrderItemRepository refundOrderItemRepository;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private OrderTransService orderTransService;
    @Autowired
    private OrderCommonService orderCommonService;
    @Autowired
    private MqSendService mqSendService;
    @Autowired
    private TuanRefundMQRecordRepository tuanRefundMQRecordRepository;

    /**
     * 退款成功
     *
     * @param refundNumber 退款单号
     * @param refundId     退款ID
     * @param refundTime   退款时间
     * @return 响应结果
     */
    public ResponseModel<Void> refundSuccess2(String refundNumber, String refundId, LocalDateTime refundTime) throws Throwable {
        return updateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.AuditSuccess, OrderRefundStatus.Refunded, (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) -> {
            orderItems.forEach(o -> o.setRefundTime(refundTime));
            refundOrderLog.setContent("退款成功");
            refundOrder.setRefundTime(refundTime);
            boolean couponDelete = true;
            if (refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                for (OrderItem orderItem : orderItems) {
                    couponDelete = coupon2Service.deleteCouponV2(refundOrder.getMallId(), refundOrder.getUserId(), orderItem.getId(), refundOrder.getAuditUser(), refundOrder.getAuditUserId());
                }
                // 需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                if (couponDelete && orderExtend != null && orderExtend.getEnableShareProfit()) {
                    Map<String, Object> context = new HashMap<>();
                    context.put("orderid", refundOrder.getOrderId());
                    try {
                        // 创建分账明细券使用状态查询任务
                        TaskInfo taskInfo = new TaskInfo();
                        taskInfo.setId(refundOrder.getId());
                        taskInfo.setKey(TaskConstant.OrderShareDetailCouponStatusTaskKey);
                        taskInfo.setContext(context);
                        taskInfo.setCustomRunTime(LocalDateTime.now().plusMinutes(5));
                        taskCenter.createTask(taskInfo);
                    } catch (Exception ignored) {
                    }
                }
            }
            addTuanRefundMQ(refundNumber);
            if (couponDelete)
                return new ResponseModel<>();
            else
                return new ResponseModel<>(CodeEnum.FAIL);
        }, true); // 暂时不检查状态，防止上线过程中有退款是中间状态，todo 流程切换完毕后需要检查状态
    }

    /**
     * 退款失败
     * @param refundNumber 退款单号
     * @param refundId 退款ID
     * @param originalFailReason 失败原因
     * @return 响应结果
     */
    public ResponseModel<Void> refundFailed2(String refundNumber, String refundId, final String originalFailReason) throws Throwable {
        return updateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.ManualRefund, OrderRefundStatus.RefundFailed, (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) -> {
            String failReason = "";
            if (!StringUtils.isEmpty(originalFailReason) && originalFailReason.length() > 200)
                failReason = originalFailReason.substring(0, 200);
            refundOrderLog.setContent(String.format("退款失败:%s", failReason));
            refundOrder.setRefundRemark(failReason);
            boolean success = true;
            if (refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                for (OrderItem orderItem : orderItems) {
                    success = coupon2Service.freezeCouponV2(false, refundOrder.getMallId(), refundOrder.getUserId(), orderItem.getId(), 1, "system", true);
                }
            }
            if (success)
                return new ResponseModel<>();
            else
                return new ResponseModel<>(CodeEnum.UnFreezeCouponFailed);
        }, true); // 暂时不检查状态，防止上线过程中有退款是中间状态，todo 流程切换完毕后需要检查状态
    }

    /**
     * 更新退款单状态
     *
     * @param refundNumber    退款单号
     * @param refundId        退款ID
     * @param oldStatus       旧状态
     * @param newStatus       新状态
     * @param beforeUpdate    更新前回调
     * @param skipStatusCheck 是否跳过状态检查
     * @return 响应结果
     */
    private ResponseModel<Void> updateRefundOrderStatus(String refundNumber, String refundId, OrderRefundStatus oldStatus, OrderRefundStatus newStatus,
                                              Function6<RefundOrder, RefundOrderLog, Order, List<OrderItem>, List<OrderItemLog>, OrderExtend, ResponseModel<Void>> beforeUpdate,
                                              boolean skipStatusCheck) throws Throwable {
        try {
            if (StringUtils.isEmpty(refundNumber))
                return new ResponseModel<>(CodeEnum.RefundOrderIdEmpty);
            RefundOrder refundOrder = getRefundOrderByRefundNumber(refundNumber);
            if (refundOrder == null)
                return new ResponseModel<>(CodeEnum.RefundOrderNotFound);
            if (refundOrder.getRefundStatus() == newStatus.getCode())
                return new ResponseModel<>();
            if (!skipStatusCheck && refundOrder.getRefundStatus() != oldStatus.getCode())
                return new ResponseModel<>(CodeEnum.InvalidRefundOrderStatus);

            List<OrderItem> orderItems;
            Order order;
            List<OrderItemLog> logs = new ArrayList<>();
            order = orderRepository.getOrder(refundOrder.getOrderId());
            if (order == null)
                return new ResponseModel<>(CodeEnum.OrderNotFound);
            // 2017-12-18 去除退款成功order的日志，避免同一订单多笔退款单同时通知时，并发导致异常。 by minghao.
            // if (refundOrder.RefundType == OrderRefundType.System)
            // {
            //     order = await _orderRepository.GetOrderAsync(refundOrder.OrderId);
            //     if (order == null)
            //         return ResponseBuilder.Create(APIResponseCode.OrderNotFound);
            //     //OrderItemLog orderLog = new OrderItemLog(order);
            //     //orderLog.OldRefundStatus = order.SystemRefundStatus;
            //     //orderLog.NewRefundStatus = newStatus;
            //     //logs.Add(orderLog);
            //     order.SystemRefundStatus = newStatus;
            //     //orderItems = await _orderItemRepository.GetOrderItemsByOrderIdAsync(order.ID);
            // }
            // else
            // {
            //     //orderItems = await _orderItemRepository.GetOrderItemsByRefundOrderIdAsync(refundOrder.OrderId, refundOrder.ID);
            // }

            OrderExtend orderExtend = orderCommonService.getOrderExtend(refundOrder.getOrderId());

            orderItems = orderItemRepository.getOrderItemsByRefundOrderId(refundOrder.getOrderId(), refundOrder.getId());
            if (orderItems == null || orderItems.isEmpty())
                return new ResponseModel<>(CodeEnum.OrderItemNotFound);
            for (OrderItem orderItem : orderItems) {
                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
                orderItemLog.setNewRefundStatus(newStatus.getCode());
                logs.add(orderItemLog);
                orderItem.setRefundStatus(newStatus.getCode());
            }
            RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
            refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());
            refundOrderLog.setNewOrderRefundStatus(newStatus.getCode());
            refundOrder.setRefundStatus(newStatus.getCode());
            refundOrder.setRefundNumber(refundId != null ? refundId : refundOrder.getRefundNumber());
            ResponseModel<Void> res = beforeUpdate.apply(refundOrder, refundOrderLog, order, orderItems, logs, orderExtend);
            if (res.getCode() != CodeEnum.SUCCESS.getCode())
                log.info("cancel coupon failed,code:{},msg:{}", res.getCode(), res.getMessage());
            boolean success = orderTransService.updateRefundOrder(refundOrder, refundOrderLog, order, orderItems, logs);
            if (success) {
                // await RefundBuyLimit(order);
                return new ResponseModel<>();
            } else {
                return new ResponseModel<>(CodeEnum.FAIL);
            }
        } catch (Throwable ex) {
            log.error(ex.getMessage(), ex);
            throw ex;
        }
    }

    private void addTuanRefundMQ(String refundNumber) {
        if (!StringUtils.isEmpty(refundNumber)) {
            RefundOrder refundOrder = getRefundOrderByRefundNumber(refundNumber);
            if (refundOrder != null) {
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
                    record.setRefundID(refundNumber);
                    record.setRefundJson(JSONUtil.toJsonStr(refundMqItem));
                    tuanRefundMQRecordRepository.insert(record);

                } catch (Exception ex) {
                    log.info("增加退款成功入MQ失败:{}", ex.getMessage());
                }
            }
        }
    }


    private RefundOrder getRefundOrderByRefundNumber(String refundNumber) {
        return refundOrderRepository.getRefundOrder(refundNumber);
    }

}
