package com.jd.mallcoo.open.repository.base;

import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

import java.util.Collection;
import java.util.List;

/**
 * open 库 MongoDB 仓储基类，
 * 复用 mc-mongodb-repository 的 MongoRepository，注入 openMongoTemplate（默认读从库）。
 * <p>
 * 覆写 insert / insertBatch 以跳过库内置的 initIncID，
 * 自增 ID 统一由 mc-mongo-utility 的 SaveEventListener 负责分配。
 */
public class OpenBaseMongoRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {

    @Autowired
    public void initRepo(@Qualifier("openMongoTemplate") MongoTemplate mongoTemplate) {
        super.initRepository(mongoTemplate, null);
    }

    @Override
    public void insert(TEntity entity) {
        getMongoTemplate().insert(entity, getCollectionName());
    }

    @Override
    public void insertBatch(Collection<TEntity> entities) {
        getMongoTemplate().insertAll(entities);
    }

    /**
     * 插入并返回实体（MongoTemplate.insert 会将生成的 ID 回填到实体上）
     */
    protected TEntity insertAndReturn(TEntity entity) {
        getMongoTemplate().insert(entity, getCollectionName());
        return entity;
    }

    /**
     * 批量插入并返回集合
     */
    protected Collection<TEntity> insertAllAndReturn(Collection<TEntity> entities) {
        getMongoTemplate().insertAll(entities);
        return entities;
    }

    private static final String ID = "_id";

    /**
     * 根据 ID 查询实体
     */
    public TEntity getById(Tkey id) {
        Query query = new Query(Criteria.where(ID).is(id));
        return get(query);
    }

    /**
     * 根据 ID 删除实体（物理删除）
     */
    public void deleteById(Tkey id) {
        Query query = new Query(Criteria.where(ID).is(id));
        getMongoTemplate().remove(query, getEntityClass());
    }

    /**
     * 通用分页查询，减少各仓储类中的分页样板代码
     */
    protected Pager<TEntity> getPageList(Query query, int pageIndex, int pageSize, Sort sort) {
        long totalCount = count(query);
        if (totalCount == 0) {
            return new Pager<>(pageIndex, pageSize, 0, null);
        }
        query.with(sort);
        query.skip((long) (pageIndex - 1) * pageSize);
        query.limit(pageSize);
        List<TEntity> data = getList(query);
        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }
}
