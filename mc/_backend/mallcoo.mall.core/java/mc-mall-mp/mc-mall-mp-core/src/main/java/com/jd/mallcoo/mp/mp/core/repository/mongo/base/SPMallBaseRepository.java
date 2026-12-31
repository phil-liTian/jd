package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.jd.mallcoo.mp.common.Pager;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

import java.util.List;

/**
 * SP 基础信息库 Repository 基类 (SP_Mall 数据库)
 * 对应 .NET: MallSPBaseRepository_Mongo<TEntity, TKey>
 * 用于 SP_Mall 数据库的操作
 *
 * @param <TEntity> 实体类型
 * @param <TKey>   主键类型
 */
public class SPMallBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    @Autowired
    public void initRepo(@Qualifier("spmallMongoProperties") MongoProperties mongoProperties, @Qualifier("spmallMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }

    public TEntity findById(TKey id) {
        return getMongoTemplate().findById(id, getEntityClass());
    }

    public void update(TKey id, TEntity orginModel) {
        getMongoTemplate().findAndReplace(Query.query(Criteria.where("_id").is(id)), orginModel);
    }

    protected Pager<TEntity> getPageList(Query query, int pageIndex, int pageSize, Sort sort) {
        long totalCount = count(query);
        if (totalCount == 0) {
            return new Pager<>(pageIndex, pageSize, 0, null);
        }
        Query pageQuery = Query.of(query).with(sort);
        pageQuery.skip((long) (pageIndex - 1) * pageSize);
        pageQuery.limit(pageSize);
        List<TEntity> data = getList(pageQuery);
        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }
}