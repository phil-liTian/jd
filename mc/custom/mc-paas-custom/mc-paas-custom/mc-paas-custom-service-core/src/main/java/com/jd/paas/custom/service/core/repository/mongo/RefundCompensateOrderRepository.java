package com.jd.paas.custom.service.core.repository.mongo;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.HashMap;
import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 17:52
 * @Desc 补偿单
 */
@Repository
public class RefundCompensateOrderRepository extends GrandJoyBaseRepository<RefundCompensateOrder, Long> {
    public boolean existDealedCompensateOrder(Long mallId, String tradeSerialNo) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(mallId)
                .and("tradeSerialNo").is(tradeSerialNo)
                .and("compensateStatus").is(2);
        return exist(new Query(criteria));
    }

    public RefundCompensateOrder findByCompensateOrderNo(long mallId, String orderNo) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(mallId)
                .and("orderNo").is(orderNo);
        return get(new Query(criteria));
    }

    public RefundCompensateOrder findByCompensateOrderNoAndPayOrderId(String orderNo, String payOrderId) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("payInfo.payOrderNo").is(orderNo)
                .and("payInfo.payOrderId").is(payOrderId);
        return get(new Query(criteria));
    }

    public void updatePayStatus(RefundCompensateOrder refundCompensateOrder) {
        Map<String, Object> update = new HashMap<>();
        update.put("payStatus",refundCompensateOrder.getPayStatus());
        update.put("payInfo",refundCompensateOrder.getPayInfo());
        update.put("compensateStatus",refundCompensateOrder.getCompensateStatus());
        updateOne(refundCompensateOrder.getId(),update);
    }

    public RefundCompensateOrder findByCompensateOrderByTradeNo(Long mallId, String tradeNo) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(mallId)
                .and("tradeSerialNo").is(tradeNo);
        return get(new Query(criteria));
    }
}
