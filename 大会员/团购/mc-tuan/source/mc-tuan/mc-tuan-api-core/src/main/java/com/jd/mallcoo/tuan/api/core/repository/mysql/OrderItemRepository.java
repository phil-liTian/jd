package com.jd.mallcoo.tuan.api.core.repository.mysql;


import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.api.core.repository.mysql.mapper.OrderItemMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.util.Collections;
import java.util.List;

@Repository
public class OrderItemRepository extends ServiceImpl<OrderItemMapper, OrderItem> {

    public List<OrderItem> getOrderItemsByOrderId(String id) {
        return lambdaQuery().eq(OrderItem::getOrderId, id).list();
    }

    public List<OrderItem> getOrderItemsByRefundOrderId(String orderId, String refundOrderId) {
        if (StringUtils.isEmpty(orderId) || StringUtils.isEmpty(refundOrderId))
            return Collections.emptyList();
        return lambdaQuery()
                .eq(OrderItem::getOrderId, orderId)
                .eq(OrderItem::getRefundOrderId, refundOrderId).list();
    }
}
