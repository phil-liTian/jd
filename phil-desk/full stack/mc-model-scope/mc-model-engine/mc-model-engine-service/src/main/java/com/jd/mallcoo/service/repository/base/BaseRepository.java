package com.jd.mallcoo.service.repository.base;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
public class BaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {

    protected MongoTemplate mongoTemplate;

    @Autowired
    public void initRepo(@Qualifier("photobonusMongoTemplate") MongoTemplate mongoTemplate, @Qualifier("photobonusMongoSequence") MongoSequence sequence) {
        this.mongoTemplate = mongoTemplate;
        super.initRepository(mongoTemplate, sequence);
    }

    public static Query generateNormalQuery() {
        Query query = new Query();
        query.addCriteria(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        return query;
    }
}
