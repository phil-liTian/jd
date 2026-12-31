package com.jd.mallcoo.tuan.api.core.repository.mongo;


import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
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

    public void insertOrderUpdate(OrderExtend orderExtend) {
        Update update = new Update();
        update.set("PayOrderId", orderExtend.getPayOrderId());
        update.set("AutoShareHours", orderExtend.getAutoShareHours());
        update.set("EnableShareProfit", orderExtend.getEnableShareProfit());
        updateOne(orderExtend.getId(), update, true);
    }

    public OrderExtend getByIdPrimary(String id) {
        Query query = Query.query(Criteria.where(ID).is(id));
        return mongoTemplatePrimary.findOne(query, OrderExtend.class);
    }
}
