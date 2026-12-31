package com.jd.paas.custom.mp.core.repository.mongo;

import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrderLog;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 17:52
 * @Desc 补偿单log
 */
@Repository
public class RefundCompensateOrderLogRepository extends GrandJoyBaseRepository<RefundCompensateOrderLog, Long> {
    public List<RefundCompensateOrderLog> getLogList(Long mallId, String orderNo) {
        Query query = new Query(Criteria.where("orderNo").is(orderNo));
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        return getList(query);
    }
}
