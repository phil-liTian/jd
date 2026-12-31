package com.jd.mallcoo.tuan.task.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrderItem;
import com.jd.mallcoo.tuan.task.core.repository.mysql.mapper.RefundOrderItemMapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class RefundOrderItemRepository extends ServiceImpl<RefundOrderItemMapper, RefundOrderItem> {

    public long getRefundOrderItemCountByRefundOrderId(String refundOrderId) {
        return lambdaQuery().eq(RefundOrderItem::getRefundOrderId, refundOrderId).count();
    }

    public RefundOrderItem getRefundOrderItemByOrderItemId(String orderItemId) {
        if (StringUtils.isEmpty(orderItemId)) {
            return null;
        }
        return lambdaQuery().eq(RefundOrderItem::getOrderItemId, orderItemId).getEntity();
    }

    public List<RefundOrderItem> getRefundOrderItemsByOrderItemIds(List<String> orderItemIds) {
        if (orderItemIds == null || orderItemIds.isEmpty()) {
            return null;
        }
        return lambdaQuery().in(RefundOrderItem::getOrderItemId, orderItemIds).list();
    }
}
