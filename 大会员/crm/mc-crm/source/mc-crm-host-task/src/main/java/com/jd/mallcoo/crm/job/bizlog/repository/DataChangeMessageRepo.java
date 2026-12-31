package com.jd.mallcoo.crm.job.bizlog.repository;

import com.jd.mallcoo.crm.job.bizlog.entity.DataChangeMessageEntity;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class DataChangeMessageRepo {
    @Autowired
    @Qualifier("mongoTemplate")
    private MongoTemplate mongoTemplate;

    public List<DataChangeMessageEntity> batchPoll() {
        Query query = new Query();
        query.limit(100).with(Sort.by(Sort.Order.asc("_id")));
        List<DataChangeMessageEntity> list = mongoTemplate.find(query, DataChangeMessageEntity.class,"CrmDataChangeMessage");
        return list;
    }

    public void delete(List<String> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        mongoTemplate.remove(query, "CrmDataChangeMessage");
    }
}
