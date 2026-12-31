package com.jd.mallcoo.auth;

import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/** 共享权限模块只读数据访问。 */
@Repository
public class ModelScopePermissionRepository {
    private static final int BIZ_STATUS_NORMAL = 1;
    private final MongoTemplate mongoTemplate;

    public ModelScopePermissionRepository(
            @Qualifier("photobonusMongoTemplate") MongoTemplate mongoTemplate) {
        this.mongoTemplate = mongoTemplate;
    }

    public ModelScopeAuthEntity getByUsername(String username) {
        Query query = new Query(Criteria.where("biz_status").is(BIZ_STATUS_NORMAL)
                .and("username").is(username));
        return mongoTemplate.findOne(query, ModelScopeAuthEntity.class);
    }
}
