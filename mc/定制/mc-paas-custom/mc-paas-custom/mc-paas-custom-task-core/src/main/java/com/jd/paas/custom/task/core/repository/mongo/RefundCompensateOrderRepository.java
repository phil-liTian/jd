package com.jd.paas.custom.task.core.repository.mongo;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 17:52
 * @Desc 补偿单
 */
@Repository
public class RefundCompensateOrderRepository extends GrandJoyBaseRepository<RefundCompensateOrder, Long> {
    public void updatePayStatus(RefundCompensateOrder refundCompensateOrder) {
        Map<String, Object> update = new HashMap<>();
        update.put("payStatus",refundCompensateOrder.getPayStatus());
        update.put("payInfo",refundCompensateOrder.getPayInfo());
        update.put("compensateStatus",refundCompensateOrder.getCompensateStatus());
        updateOne(refundCompensateOrder.getId(),update);
    }

    public RefundCompensateOrder findOneAndUpdatePayStatus(RefundCompensateOrder refundCompensateOrder) {
        Query query = new Query(Criteria.where(DBConst.ID).is(refundCompensateOrder.getId())
                .and("payStatus").is(2));
        Update update = new Update();
        update.set("payStatus",refundCompensateOrder.getPayStatus());
        update.set("payInfo",refundCompensateOrder.getPayInfo());
        update.set("compensateStatus",refundCompensateOrder.getCompensateStatus());
        return findOneAndUpdate(query,update);
    }


    public List<RefundCompensateOrder> queryPayExpiredOrderList() {
        Query query = new Query(Criteria.where(DBConst.IS_DEL).is(false)
                .and("compensateStatus").is(1)
                .and("payStatus").is(2)
                .and("payInfo.expireTime").lt(LocalDateTime.now()));
        query.limit(10);
        return getList(query);
    }
}
