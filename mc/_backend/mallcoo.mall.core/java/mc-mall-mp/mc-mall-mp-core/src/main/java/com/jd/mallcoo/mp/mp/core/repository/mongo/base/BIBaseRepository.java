package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/**
 * BI Repository 基类
 * 用于BI统计数据（MallcooStatistics数据库）
 *
 * @author mallcoo
 */
public class BIBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {


    @Autowired
    public void initRepo(@Qualifier("biMongoProperties") MongoProperties mongoProperties,
                         @Qualifier("biMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }
}
