package com.jd.mallcoo.tuan.mp.core.service;

import com.jd.mallcoo.tuan.common.utils.VersionUtil;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.*;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.TransactionStatus;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.transaction.support.DefaultTransactionDefinition;

import java.time.LocalDateTime;
import java.util.List;

@Service
public class OrderService {
    @Autowired
    private RefundOrderRepository refundOrderRep;
    @Autowired
    private OrderItemRepository orderItemRep;
    @Autowired
    private OrderItemLogRepository orderItemLogRep;
    @Autowired
    private RefundOrderLogRepository refundOrderLogRep;
    @Autowired
    private RefundOrderItemRepository refundOrderItemRep;

    @Transactional(rollbackFor = Exception.class)
    public boolean refundSuccess(OrderItem orderItem, OrderItemLog orderItemLog, RefundOrder refundOrder, RefundOrderLog refundOrderLog) {
        if (!orderItemLogRep.insert(orderItemLog)) {
            return false;
        }
        VersionUtil.updateVersion(orderItem);
        if (!orderItemRep.update(orderItem)) {
            return false;
        }
        VersionUtil.updateVersion(refundOrder);
        if (!refundOrderRep.updateOrder(refundOrder)) {
            return false;
        }
        return refundOrderLogRep.insertRefundOrderLog(refundOrderLog);
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean refundSuccessBatch(List<OrderItem> orderItems, List<OrderItemLog> orderItemLogs,
                                      RefundOrder refundOrder, RefundOrderLog refundOrderLog) {
        for (OrderItemLog log : orderItemLogs) {
            if (!orderItemLogRep.insert(log)) {
                return false;
            }
        }
        for (OrderItem item : orderItems) {
            VersionUtil.updateVersion(item);
            if (!orderItemRep.update(item)) {
                return false;
            }
        }
        VersionUtil.updateVersion(refundOrder);
        if (!refundOrderRep.updateOrder(refundOrder)) {
            return false;
        }
        return refundOrderLogRep.insertRefundOrderLog(refundOrderLog);
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean updateOrderItem(OrderItem orderItem, OrderItemLog log) {
        log.generateId();
        log.setTime(LocalDateTime.now());
        VersionUtil.updateVersion(orderItem);
        orderItemRep.update(orderItem);
        orderItemLogRep.insert(log);
        return true;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean insertRefundOrder(RefundOrder refundOrder, RefundOrderItem refundOrderItem, OrderItem orderItem, OrderItemLog log) {
        log.generateId();
        log.setTime(LocalDateTime.now());
        refundOrderRep.save(refundOrder);
        refundOrderItemRep.save(refundOrderItem);
        VersionUtil.updateVersion(orderItem);
        orderItemRep.update(orderItem);
        orderItemLogRep.insert(log);
        return true;
    }
}
