package com.jd.mallcoo.service.core.repository.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * @author gelian
 * @date 2025/1/10
 */
public class SPMallBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("spMallMongoTemplate") MongoTemplate mongoTemplate, @Qualifier("spMallMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}
