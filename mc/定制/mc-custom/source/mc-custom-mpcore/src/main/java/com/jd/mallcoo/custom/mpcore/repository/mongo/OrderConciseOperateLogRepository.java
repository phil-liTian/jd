package com.jd.mallcoo.custom.mpcore.repository.mongo;

import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.OrderConciseOperateLog;
import org.springframework.stereotype.Repository;

@Repository
public class OrderConciseOperateLogRepository extends BaseIDRepository<OrderConciseOperateLog> {

//    public void save(Long sourceID, String sourceName, ConciseOperateLog log) {
//        mongoTemplate.insert(log);
//    }

    public void save(Long mallID, String sourceNo, String sourceName, ConciseOperateLog log) {
        OrderConciseOperateLog dbLog = OrderConciseOperateLog.CreateEntity(OrderConciseOperateLog.class);
        dbLog.setMallid(mallID);
        dbLog.setSourceNo(sourceNo);
        dbLog.setSourceTable(sourceName);
        dbLog.setOperatorID(log.getOperatorID());
        dbLog.setOperatorName(log.getOperatorName());
        dbLog.setRemarks(log.getRemarks());
        dbLog.setOperatorTime(log.getOperatorTime());
        mongoTemplate.insert(dbLog);
    }
}
