package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * OPService基础信息库 Repository 基类 (SP_OPService 数据库)
 * 对应 .NET: OPServiceBaseRepo<TEntity, TKey>
 * 用于 SP_OPService 数据库的操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 */
public class OPServiceBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    @Autowired
    public void initRepo(@Qualifier("opServiceMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("opServiceMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }

    public String getDatabaseName() {
        return "SP_OPService";
    }

    public String getConnectionStringKey() {
        return "MongoDB_SP_OPService";
    }
}