package com.jd.mallcoo.mp.task.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/**
 * SP 基础信息库 Repository 基类 (SP_Mall 数据库)
 * 对应 .NET: MallSPBaseRepository_Mongo<TEntity, TKey>
 * 用于 SP_Mall 数据库的操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 */
public class MallSPBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    @Autowired
    public void initRepo(@Qualifier("mallMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("mallMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }

    public String getDatabaseName() {
        return "Mall";
    }

    public String getConnectionStringKey() {
        return "MongoDB_Mall";
    }

    public TEntity findById(TKey id) {
        return getMongoTemplate().findById(id, getEntityClass());
    }

    public void update(TKey id, TEntity orginModel) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(id)), orginModel);
    }
}