package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.pojo.mongo.BatchDeliveryCouponRecord;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class BatchDeliveryCouponRecordRepository extends TuanBaseRepository<BatchDeliveryCouponRecord, String> {

    /**
     * 获取该订单项下批次发券记录
     *
     * @param orderItemId 订单项ID
     * @return 批次发券记录列表
     */
    public List<BatchDeliveryCouponRecord> getListByOrderItemId(String orderItemId) {
        Criteria criteria = Criteria.where("OrderItemID").is(orderItemId);
        Query query = new Query(criteria);
        return getList(query);
    }

}
