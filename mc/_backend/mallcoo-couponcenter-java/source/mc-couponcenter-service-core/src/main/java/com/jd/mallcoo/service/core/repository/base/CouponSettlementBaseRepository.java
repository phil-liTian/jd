package com.jd.mallcoo.service.core.repository.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * Incentive 库仓储
 * @author gelian
 * @date 2025/1/9
 */
public class CouponSettlementBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("couponSettlementMongoTemplate") MongoTemplate mongoTemplate, @Qualifier("couponSettlementMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}
