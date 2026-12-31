package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * 开放平台基础仓储 Repository 基类 (OpenPlatform_Ext 数据库)
 * 对应 .NET: Ext_OpenPlatformBaseRepositoryAsync_Mongo<TEntity, TKey>
 * 用于 OpenPlatform_Ext 数据库的操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 */
public class ExtOpenPlatformBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    @Autowired
    public void initRepo(@Qualifier("openPlatformMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("openPlatformMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }

    public String getDatabaseName() {
        return "OpenPlatform_Ext";
    }

    public String getConnectionStringKey() {
        return "MongoDB_SP_Mall";
    }
}