package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * VCode 验证码库 Repository 基类 (SP_VCode 数据库)
 * 对应 .NET: VCodeBaseRepository_Mongo<TEntity, TKey>
 * 用于验证码数据库的操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 */
public class VCodeBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    @Autowired
    public void initRepo(@Qualifier("vcodeMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("vcodeMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }

    public String getDatabaseName() {
        return "SP_VCode";
    }

    public String getConnectionStringKey() {
        return "MongoDB_SP_Mall";
    }
}
