package com.jd.mallcoo.mp.repository.base;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.jd.mallcoo.mp.filter.CriteriaBase;
import com.jd.mallcoo.mp.filter.PagingResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

import java.lang.reflect.ParameterizedType;

/**
 * 管理端 MongoDB Repository 基类。
 *
 * @param <TEntity> 实体类型
 * @param <Tkey>> 主键类型
 */
public class BaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {

    protected MongoTemplate mongoTemplate;

    @Autowired
    public void initRepo(@Qualifier("photobonusMongoTemplate") MongoTemplate mongoTemplate,
                         @Qualifier("photobonusMongoSequence") MongoSequence sequence) {
        this.mongoTemplate = mongoTemplate;
        super.initRepository(mongoTemplate, sequence);
    }

    /**
     * 列表查询
     */
    public PagingResult<TEntity> getList(CriteriaBase<TEntity> criteria) {
        var clazz = (Class<TEntity>) ((ParameterizedType) getClass().getGenericSuperclass()).getActualTypeArguments()[0];
        var query = criteria.queryDefinition();
        var availCnt = mongoTemplate.count(query, clazz);
        criteria.getPaging().rectify(availCnt);

        Sort sort = Sort.by(Sort.Direction.DESC, "_id");
        query.with(sort).skip(criteria.skip()).limit(criteria.limit());
        var entities = mongoTemplate.find(query, clazz);

        return PagingResult.of(entities, criteria.getPaging());
    }

    public static Query generateNormalQuery() {
        Query query = new Query();
        query.addCriteria(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        return query;
    }
}
