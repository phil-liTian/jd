package com.jd.mallcoo.tuan.service.core.repository.mysql;


import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.service.core.repository.mysql.mapper.OrderItemMapper;
import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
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

    public long getOrderItemsCountByOrderId(String orderId) {
        return lambdaQuery().eq(OrderItem::getOrderId, orderId)
                .eq(OrderItem::getRefundStatus, OrderRefundStatus.None).count();
    }

    /**
     * 根据Id和MallId获取订单明细
     *
     * @param id     订单明细ID
     * @param mallId 商城ID
     * @return 订单明细信息
     */
    public OrderItem getOrderItemByIdAndMallId(String id, Long mallId) {
        if (StringUtils.isEmpty(id)) {
            return null;
        }
        return lambdaQuery().eq(OrderItem::getMallId, mallId)
                .eq(OrderItem::getId, id).getEntity();
    }
}
