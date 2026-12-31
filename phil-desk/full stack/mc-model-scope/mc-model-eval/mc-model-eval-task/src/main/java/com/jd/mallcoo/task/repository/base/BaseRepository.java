package com.jd.mallcoo.task.repository.base;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/** task MongoDB Repository 基类。 */
public class BaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {
    protected MongoTemplate mongoTemplate;

    @Autowired
    public void initRepo(@Qualifier("photobonusMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("photobonusMongoSequence") MongoSequence sequence) {
        this.mongoTemplate = mongoTemplate;
        super.initRepository(mongoTemplate, sequence);
    }

    public static Query generateNormalQuery() {
        var query = new Query();
        query.addCriteria(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        return query;
    }
}
