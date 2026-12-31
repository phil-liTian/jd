package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.pojo.mongo.TuanShareOrder;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class TuanShareOrderRepository extends TuanBaseRepository<TuanShareOrder, String> {

    @Autowired
    private MongoTemplate mongoTemplatePrimary;

    public List<TuanShareOrder> getListByTuanOrderId(long mallId, String tuanOrderId) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("TuanOrderId").is(tuanOrderId);
        Query query = new Query(criteria);
        return mongoTemplatePrimary.find(query, TuanShareOrder.class);
    }

}
