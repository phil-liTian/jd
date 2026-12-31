package com.jd.mallcoo.tuan.api.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.api.core.repository.mysql.mapper.RefundOrderMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class RefundOrderRepository extends ServiceImpl<RefundOrderMapper, RefundOrder> {

    public RefundOrder getRefundOrder(String id) {
        return baseMapper.selectById(id);
    }

    /**
     * 根据订单号获取退款单
     */
    public List<RefundOrder> getRefundOrderByMallIdOrderId(String orderId, long mallId) {
        return lambdaQuery()
                .eq(RefundOrder::getMallId, mallId)
                .eq(RefundOrder::getOrderId, orderId).list();
    }
}
