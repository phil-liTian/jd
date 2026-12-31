package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class OrderExtendRepository extends TuanBaseRepository<OrderExtend, String> {

    @Autowired
    private MongoTemplate mongoTemplatePrimary;

    public List<OrderExtend> getByIds(List<String> ids) {
        return getList(Query.query(Criteria.where(ID).in(ids)));
    }

    public OrderExtend getByIdPrimary(String id) {
        Query query = Query.query(Criteria.where(ID).is(id));
        return mongoTemplatePrimary.findOne(query, OrderExtend.class);
    }

    /**
     * 变更解冻信息字段
     * @param orderExtend 订单扩展信息
     */
    public void updateUnFreezeInfo(OrderExtend orderExtend) {
        Criteria criteria = Criteria.where(ID).is(orderExtend.getId());
        Update update = new Update()
                .set("PayFinishShareOrderId", orderExtend.getPayFinishShareOrderId())
                .set("TuanFinishShareOrderId", orderExtend.getTuanFinishShareOrderId())
                .set("FreezeStatus", orderExtend.getFreezeStatus());
        Query query = new Query(criteria);
        updateOne(query, update);
    }

    public void updateOrderExtendShareStatus(String orderId, int status) {
        Criteria criteria = Criteria.where(ID).is(orderId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("ShareStatus", status);
        updateOne(query, update);
    }

    /**
     * 变更解冻成功信息
     * @param orderExtend
     */
    public void updateUnFreezeSuccessInfo(OrderExtend orderExtend) {
        Criteria criteria = Criteria.where(ID).is(orderExtend.getId());
        Query query = new Query(criteria);
        Update update = new Update()
                .set("FinishShareTime", orderExtend.getFinishShareTime())
                .set("FreezeStatus", orderExtend.getFreezeStatus());
        updateOne(query, update);
    }
}
