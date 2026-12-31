package com.jd.paas.custom.api.core.repository.mongo;

import com.jd.paas.custom.api.contract.request.RefundCompensateOrderListRequest;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrder;
import org.apache.commons.collections4.CollectionUtils;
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
    public RefundCompensateOrder findByCompensateOrderNo(long mallId, String orderNo) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(mallId)
                .and("orderNo").is(orderNo);
        return get(new Query(criteria));
    }

    public void updatePayStatus(RefundCompensateOrder refundCompensateOrder) {
        Map<String, Object> update = new HashMap<>();
        update.put("payStatus",refundCompensateOrder.getPayStatus());
        update.put("payInfo",refundCompensateOrder.getPayInfo());
        updateOne(refundCompensateOrder.getId(),update);
    }

    public Pager<RefundCompensateOrder> getListPage(Long userId, RefundCompensateOrderListRequest request) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("mallId").is(request.getMallId())
                .and("userId").is(userId);
        if(CollectionUtils.isNotEmpty(request.getCompensateStatusList())){
            criteria.and("compensateStatus").in(request.getCompensateStatusList());
        }
        return getPage(request.getPageIndex(), request.getPageSize(), criteria,
                RefundCompensateOrder.class,"CreateTime");
    }
}
