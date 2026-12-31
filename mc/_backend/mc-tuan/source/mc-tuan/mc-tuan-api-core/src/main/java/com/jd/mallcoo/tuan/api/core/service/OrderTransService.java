package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.tuan.api.core.repository.mysql.*;
import com.jd.mallcoo.tuan.common.utils.VersionUtil;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.ReflectionUtils;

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
    @Autowired
    private OrderGoodsInfoRepository orderGoodsInfoRepository;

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
    public boolean updateOrder(Order order, OrderItemLog log) {
        LocalDateTime now = LocalDateTime.now();
        if (log != null ) {
            log.generateId();
            log.setTime(now);
            orderItemLogRepository.save(log);
        }
        if (order != null) {
            VersionUtil.updateVersion(order);
            orderRepository.updateById(order);
        }
        return true;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean insertOrder(Order order, List<OrderItem> items, List<OrderGoodsInfo> goodsList) {
        if (goodsList != null && !goodsList.isEmpty()) {
            orderGoodsInfoRepository.saveBatch(goodsList);
        }
        if (order != null)
            orderRepository.save(order);
        if (items != null && !items.isEmpty())
            orderItemRepository.saveBatch(items);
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
    public boolean updateRefundOrder(RefundOrder refundOrder, List<RefundOrderItem> refundOrderItems, List<OrderItemLog> orderItemLogs, List<OrderItem> orderItems) {
        if (refundOrder != null)
            refundOrderRepository.save(refundOrder);
        if (refundOrderItems != null)
            refundOrderItemRepository.saveBatch(refundOrderItems);
        if (orderItemLogs != null) {
            orderItemLogRepository.saveBatch(orderItemLogs);
        }
        if (orderItems != null && !orderItems.isEmpty()) {
            VersionUtil.updateVersion(orderItems);
            orderItemRepository.updateBatchById(orderItems);
        }
        return true;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean saveOrderItemAndLog(OrderItemLog orderItemLog, OrderItem orderItem) {
        if (orderItemLog != null )
            orderItemLogRepository.save(orderItemLog);
        if (orderItem != null) {
            VersionUtil.updateVersion(orderItem);
            orderItemRepository.updateById(orderItem);
        }
        return true;
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean refundSuccessSingleUpdate(OrderItem orderItem, OrderItemLog orderItemLog, RefundOrder refundOrder, RefundOrderLog refundOrderLog) {
        if (orderItemLog != null )
            orderItemLogRepository.save(orderItemLog);
        if (refundOrderLog != null )
            refundOrderLogRepository.save(refundOrderLog);
        if (orderItem != null) {
            VersionUtil.updateVersion(orderItem);
            orderItemRepository.updateById(orderItem);
        }
        if (refundOrder != null) {
            VersionUtil.updateVersion(refundOrder);
            refundOrderRepository.updateById(refundOrder);
        }
        return true;
    }
}
