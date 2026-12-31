package com.jd.mallcoo.tuan.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
public class SpMallBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("spMallMongoProperties") MongoProperties mongoProperties, @Qualifier("spMallMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }
}
