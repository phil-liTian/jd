package com.jd.mallcoo.sms.center.api.core.repository.mongo;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
public class UserBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("userMongoProperties") MongoProperties mongoProperties, @Qualifier("userMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }
}
