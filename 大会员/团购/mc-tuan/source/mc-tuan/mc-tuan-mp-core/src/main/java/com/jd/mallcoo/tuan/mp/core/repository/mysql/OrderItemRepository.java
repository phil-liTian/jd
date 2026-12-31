package com.jd.mallcoo.tuan.mp.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.mapper.OrderItemMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class OrderItemRepository extends ServiceImpl<OrderItemMapper, OrderItem> {
    public List<OrderItem> getlistByOrderIds(List<String> oids) {
        return lambdaQuery().in(OrderItem::getOrderId, oids).list();
    }

    public boolean update(OrderItem orderItem) {
        orderItem.setVersion(orderItem.getVersion() + 1);
        return updateById(orderItem);
    }

    public List<OrderItem> getListByRefundOrderId(String orderId, String id) {
        return lambdaQuery().eq(OrderItem::getOrderId, orderId)
                .eq(OrderItem::getRefundOrderId, id).list();
    }

    public List<OrderItem> getByRefundOrderIds(List<String> oids, List<String> rids) {
        return lambdaQuery().in(OrderItem::getOrderId, oids)
                .in(OrderItem::getRefundOrderId, rids).list();
    }

    public List<OrderItem> getList(String orderId) {
        return lambdaQuery().eq(OrderItem::getOrderId, orderId).orderByDesc(OrderItem::getId).list();
    }

    public OrderItem getByRefundOrderId(String orderId, String refundOrderId) {
        return lambdaQuery().eq(OrderItem::getOrderId, orderId)
                .eq(OrderItem::getRefundOrderId, refundOrderId).one();
    }

    public List<OrderItem> getListByIds(List<String> oids) {
        return lambdaQuery().in(OrderItem::getId, oids).ge(OrderItem::getTuanVersion, 0).list();
    }
}
