package com.jd.mallcoo.tuan.service.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.service.core.repository.mysql.mapper.RefundOrderItemMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrderItem;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class RefundOrderItemRepository extends ServiceImpl<RefundOrderItemMapper, RefundOrderItem> {

    public List<RefundOrderItem> getRefundOrderItemListByRefundOrderId(String id) {
        return lambdaQuery().eq(RefundOrderItem::getRefundOrderId, id).list();
    }

    public long getRefundOrderItemCountByRefundOrderId(String refundOrderId) {
        return lambdaQuery().eq(RefundOrderItem::getRefundOrderId, refundOrderId).count();
    }
}
