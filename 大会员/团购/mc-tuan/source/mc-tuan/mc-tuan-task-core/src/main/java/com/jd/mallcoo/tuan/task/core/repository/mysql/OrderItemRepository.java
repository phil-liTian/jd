package com.jd.mallcoo.tuan.task.core.repository.mysql;


import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.task.core.repository.mysql.mapper.OrderItemMapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.util.Collections;
import java.util.List;

@Repository
public class OrderItemRepository extends ServiceImpl<OrderItemMapper, OrderItem> {

    public List<OrderItem> getlistByOrderIds(List<String> oids) {
        return lambdaQuery().in(OrderItem::getOrderId, oids).list();
    }

    public List<OrderItem> getOrderItemsByOrderId(String orderId) {
        return lambdaQuery().eq(OrderItem::getOrderId, orderId).list();
    }

    public List<OrderItem> getOrderItemsByRefundOrderId(String orderId, String refundOrderId) {
        if (StringUtils.isEmpty(orderId) || StringUtils.isEmpty(refundOrderId))
            return Collections.emptyList();
        return lambdaQuery()
                .eq(OrderItem::getOrderId, orderId)
                .eq(OrderItem::getRefundOrderId, refundOrderId).list();
    }

    public long getOrderItemsCountByOrderId(String orderId) {
        return lambdaQuery().eq(OrderItem::getOrderId, orderId)
                .eq(OrderItem::getRefundStatus, OrderRefundStatus.None).count();
    }

    public OrderItem getOrderItem(String id) {
        if (StringUtils.isEmpty(id)) {
            return null;
        }
        return baseMapper.selectById(id);
    }
}
