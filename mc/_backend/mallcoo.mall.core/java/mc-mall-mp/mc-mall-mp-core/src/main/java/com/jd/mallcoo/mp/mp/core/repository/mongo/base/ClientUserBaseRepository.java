package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/**
 * 用户中心基础信息库 Repository 基类 (SP_UserCenter 数据库)
 * 对应 .NET: ClientUserBaseRepository_Mongo<TEntity, TKey>
 * 用于 SP_UserCenter 数据库的操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 */
public class ClientUserBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    /**
     * 初始化 Repository
     * 通过依赖注入设置 MongoTemplate 和 MongoSequence
     *
     * @param mongoTemplate MongoDB 模板
     * @param sequence      自增序列
     */
    @Autowired
    public void initRepo(@Qualifier("userCenterMongoProperties") MongoProperties mongoProperties,
                         @Qualifier("userCenterMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }

    /**
     * 获取数据库名称
     * 对应 .NET: dbName = "SP_UserCenter"
     *
     * @return 数据库名称
     */
    public String getDatabaseName() {
        return "SP_UserCenter";
    }

    /**
     * 根据Query查询单个实体
     * @param query 查询条件
     * @return 实体
     */
    public TEntity findOne(org.springframework.data.mongodb.core.query.Query query) {
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public void update(TKey id, TEntity orginModel) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(id)), orginModel);
    }

    /**
     * 根据Query查询列表
     * @param query 查询条件
     * @return 实体列表
     */
    public java.util.List<TEntity> getList(org.springframework.data.mongodb.core.query.Query query) {
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据ID查询实体
     * @param id 主键
     * @return 实体
     */
    public TEntity findById(TKey id) {
        return get(Query.query(Criteria.where("_id").is(id)));
    }

    /**
     * 查询所有实体
     * @return 实体列表
     */
    public java.util.List<TEntity> findAll() {
        return getMongoTemplate().findAll(getEntityClass());
    }
}
