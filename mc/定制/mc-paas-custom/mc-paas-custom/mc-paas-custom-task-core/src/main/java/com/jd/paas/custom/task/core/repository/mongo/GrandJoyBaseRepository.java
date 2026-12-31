package com.jd.paas.custom.task.core.repository.mongo;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
public class GrandJoyBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("garndjoyMongoTemplate") MongoTemplate mongoTemplate, @Qualifier("paasCustomMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}
