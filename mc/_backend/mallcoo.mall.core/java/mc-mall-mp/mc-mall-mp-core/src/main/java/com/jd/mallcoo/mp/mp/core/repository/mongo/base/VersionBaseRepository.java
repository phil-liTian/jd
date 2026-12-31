package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * 版本基础信息库 Repository 基类 (MallcooVersion 数据库)
 * 对应 .NET: VersionBaseRepository_Mongo<TEntity, TKey>
 * 用于 MallcooVersion 数据库的操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 */
public class VersionBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    @Autowired
    public void initRepo(@Qualifier("versionMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("versionMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }

    public String getDatabaseName() {
        return "MallcooVersion";
    }

    public String getConnectionStringKey() {
        return "MongoDB_Mall";
    }
}