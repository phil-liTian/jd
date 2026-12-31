package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/**
 * BzLog 基础 Repository 基类 (BzLog 数据库)
 * 对应 .NET: Mallcoo.BzLog.BaseRepository.Mongo.BzLogBaseRepository_Mongo<TEntity, TKey>
 * <p>
 * 绑定 BzLog 数据源，供 BzLogRepository 继承。
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 * @author mallcoo
 */
public class BzLogBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    /**
     * 初始化 BzLog 数据源
     *
     * @param mongoProperties BzLog MongoDB 配置
     * @param sequence       BzLog 自增序列
     */
    @Autowired
    public void initRepo(@Qualifier("bzlogMongoProperties") MongoProperties mongoProperties,
                         @Qualifier("bzlogMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }

    /**
     * 按主键ID查询单条记录
     *
     * @param id 主键
     * @return 实体对象
     */
    public TEntity findById(TKey id) {
        return getMongoTemplate().findById(id, getEntityClass());
    }

    /**
     * 按主键ID替换整条记录
     *
     * @param id        主键
     * @param originModel 原始模型
     */
    public void update(TKey id, TEntity originModel) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(id)), originModel);
    }
}
