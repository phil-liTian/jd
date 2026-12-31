package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.restaurant.MallQueueConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 商场排队配置 Repository
 * 对应 .NET: MallQueueConfigRepo
 */
@Repository
public class MallQueueConfigRepo extends SPMallBaseRepository<MallQueueConfig, Long> {

    public MallQueueConfig findByMallID(Long mallID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        return get(query);
    }
}
