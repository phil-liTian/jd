package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.tuan.common.utils.VersionUtil;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import com.jd.mallcoo.tuan.service.core.repository.mysql.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.time.LocalDateTime;
import java.util.List;

@Service
public class OrderTransService {
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private OrderItemLogRepository orderItemLogRepository;
    @Autowired
    private RefundOrderRepository refundOrderRepository;
    @Autowired
    private RefundOrderItemRepository refundOrderItemRepository;
    @Autowired
    private RefundOrderLogRepository refundOrderLogRepository;

    @Transactional(rollbackFor = Exception.class)
    public boolean updateOrder(Order order, List<OrderItem> orderItems, List<OrderItemLog> logs) {
        LocalDateTime now = LocalDateTime.now();
        if (logs != null && !logs.isEmpty()) {
            for (OrderItemLog l : logs) {
                l.generateId();
                l.setTime(now);
            }
            orderItemLogRepository.saveBatch(logs);
        }
        if (order != null) {
            VersionUtil.updateVersion(order);
            orderRepository.updateById(order);
        }
        if (orderItems != null && !orderItems.isEmpty()) {
            VersionUtil.updateVersion(orderItems);
            orderItemRepository.updateBatchById(orderItems);
        }
        return true;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean updateRefundOrder(RefundOrder refundOrder, RefundOrderLog log, Order order, List<OrderItem> orderItems, List<OrderItemLog> logs) {
        if (log != null)
            refundOrderLogRepository.insertRefundOrderLog(log);
        if (logs != null && !logs.isEmpty())
            orderItemLogRepository.saveBatch(logs);
        if (order != null) {
            VersionUtil.updateVersion(order);
            orderRepository.updateById(order);
        }
        if (orderItems != null && !orderItems.isEmpty()) {
            VersionUtil.updateVersion(orderItems);
            orderItemRepository.updateBatchById(orderItems);
        }
        if (refundOrder != null) {
            VersionUtil.updateVersion(refundOrder);
            refundOrderRepository.updateById(refundOrder);
        }
        return true;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean insertSystemRefundOrder(RefundOrder refundOrder, Order order, List<RefundOrderItem> refundOrderItems, List<OrderItem> orderItems, List<OrderItemLog> logs) {
        if (refundOrder != null)
            refundOrderRepository.save(refundOrder);
        if (logs != null && !logs.isEmpty())
            orderItemLogRepository.saveBatch(logs);
        if (refundOrderItems != null && !refundOrderItems.isEmpty())
            refundOrderItemRepository.saveBatch(refundOrderItems);
        if (order != null) {
            VersionUtil.updateVersion(order);
            orderRepository.updateById(order);
        }
        if (orderItems != null && !orderItems.isEmpty()) {
            VersionUtil.updateVersion(orderItems);
            orderItemRepository.updateBatchById(orderItems);
        }
        return true;
    }
}
