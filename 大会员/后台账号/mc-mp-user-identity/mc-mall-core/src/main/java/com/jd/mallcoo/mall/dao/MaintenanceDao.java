package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.Maintenance;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/26 10:24
 */
@Component
public class MaintenanceDao {

    private static final String MALL_ID = "MallID";

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    /**
     * 通过商场ID查询维保信息
     *
     * @param mallId 商场ID
     * @return
     */
    public Maintenance getByMallId(long mallId) {
        Query query = new Query(Criteria.where(MALL_ID).is(mallId));
        return mongoTemplate.findOne(query, Maintenance.class);
    }
}
