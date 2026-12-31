package com.jd.mallcoo.invitelease.api.core.repository.mongo;


import com.jd.mallcoo.invitelease.api.contract.base.BasePageRequest;
import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;

import java.lang.reflect.ParameterizedType;
import java.time.LocalDateTime;
import java.util.List;


public class BaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("InviteLeaseMongoTemplate") MongoTemplate mongoTemplate, @Qualifier("InviteLeaseMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }


    public long countPrimary(Criteria criteria) {
        Query query = new Query(criteria);
        try {
            getMongoTemplate().setReadPreference(ReadPreference.primaryPreferred());
            return getMongoTemplate().count(query, getClassT());
        }
        finally {
            getMongoTemplate().setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    public boolean existsPrimary(Criteria criteria) {
        Query query = new Query(criteria);
        try {
            getMongoTemplate().setReadPreference(ReadPreference.primaryPreferred());
            return getMongoTemplate().exists(query, getClassT());
        }
        finally {
            getMongoTemplate().setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    public <TEntity extends BaseEntity> TEntity saveEntity(TEntity t) {
        try {
            t.setUpdateTime(LocalDateTime.now());
            if (t.getId() > 0) {
                if (updateById(t)) {
                    return queryById(t);
                }
                return null;
            } else {
                t.setCreateTime(LocalDateTime.now());
                t.setDel(false);
                t= this.getMongoTemplate().insert(t);
                return t;
            }
        } finally {
            t.getChangeMap().clear();
        }
    }

    public <TEntity extends BaseEntity> TEntity queryById(TEntity t) {
        var query = createQuery(t);
        if (query == null) {
            return null;
        }
        var entity = this.getMongoTemplate().findOne(query, t.getClass());
        if (entity != null) {
            return (TEntity) entity;
        }
        return null;
    }

    public <TEntity extends BaseEntity> TEntity queryById(long id) {
        var entity = this.getMongoTemplate().findOne(new Query(Criteria.where(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true)), getClassT());
        if (entity != null) {
            return (TEntity) entity;
        }
        return null;
    }

    public <TEntity extends BaseEntity> TEntity queryOne(Criteria criteria) {
        var entity = this.getMongoTemplate().findOne(new Query(criteria), getClassT());
        if (entity != null) {
            return (TEntity) entity;
        }
        return null;
    }


    public <TEntity extends BaseEntity> TEntity queryOne(Criteria criteria, Boolean isPrimary) {

        if(!isPrimary){
            var entity = this.getMongoTemplate().findOne(new Query(criteria), getClassT());
            if (entity != null) {
                return (TEntity) entity;
            }
        }

        try {
            this.getMongoTemplate().setReadPreference(ReadPreference.primaryPreferred());
            var entity = this.getMongoTemplate().findOne(new Query(criteria), getClassT());
            if (entity != null) {
                return (TEntity) entity;
            }
        }
        finally {
            this.getMongoTemplate().setReadPreference(ReadPreference.secondaryPreferred());
        }

        return null;
    }

    public List<TEntity> query(Query query) {
        return this.getList(query);
    }

    public List<TEntity> query(Criteria criteria, Boolean isPrimary) {
        Query query = new Query(criteria);
        if(!isPrimary){
            return this.getList(query);
        }
        try {
            this.getMongoTemplate().setReadPreference(ReadPreference.primaryPreferred());
            return this.getMongoTemplate().find(query, getClassT());
        }
        finally {
            this.getMongoTemplate().setReadPreference(ReadPreference.secondaryPreferred());
        }

    }

    public <TEntity extends BaseEntity> Boolean updateById(TEntity t) {
        var query = createQuery(t,false);
        var update = createUpdate(t);
        if (query == null || update == null) {
            return false;
        }
        this.getMongoTemplate().upsert(query, update, t.getClass());
        return true;
    }

    protected <TEntity extends BaseEntity> Update createUpdate(TEntity entity) {
        if ((entity.getChangeMap().containsKey(DBConsts.ID) && entity.getChangeMap().size() == 1)
                || entity.getChangeMap().size() == 0) {
            return null;
        }
        Update update = new Update();
        entity.getChangeMap().forEach((key, val) -> {
            if (!key.equals("id")) {
                update.set(key, val);
            }
        });
        return update;
    }

    protected <TEntity extends BaseEntity> Query createQuery(TEntity entity) {
        return createQuery(entity,true);
    }
    protected <TEntity extends BaseEntity> Query createQuery(TEntity entity,Boolean setDel) {
        if (entity.getChangeMap().containsKey("id")) {
                Criteria criteria = Criteria.where(DBConsts.ID).is(entity.getId());
            if(setDel){
                criteria = setIsDel(criteria);
            }
            return new Query(criteria);
        }
        return null;
    }

    private Criteria setIsDel(Criteria criteria) {
        if(criteria.getCriteriaObject().containsKey(DBConsts.IS_DEL))
            return criteria;
        if (criteria == null) {
            return Criteria.where("IsDel").ne(true);
        }
        return criteria.and("IsDel").ne(true);
    }


    public <ResponseT> Pager<ResponseT> getPageList(Criteria criteria,
                                                    BasePageRequest request,
                                                    String sortPropertyName,
                                                    Sort.Direction direction,
                                                    Class<ResponseT> clazz) {
        setIsDel(criteria);
        Query query = new Query(criteria);
        long totalCount = this.getMongoTemplate().count(query, getClassT());
        if (request.getPageIndex() > 0 && request.isUsePage()) {
            query.skip((request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
        }
        if (sortPropertyName != null && StringUtils.isNotEmpty(sortPropertyName)) {
            query.with(Sort.by(direction, sortPropertyName));
        } else {
            query.with(Sort.by(direction, DBConsts.ID));
        }
        var list = this.getMongoTemplate().find(query, getClassT());
        List<ResponseT> dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }


    public <ResponseT> Pager<ResponseT> getPageList(Criteria criteria,
                                                    BasePageRequest request,
                                                    Sort sort,
                                                    Class<ResponseT> clazz) {
        setIsDel(criteria);
        Query query = new Query(criteria);
        long totalCount = this.getMongoTemplate().count(query, getClassT());
        if (request.getPageIndex() > 0 && request.isUsePage()) {
            query.skip((request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
        }
        if (sort != null) {
            query.with(sort);
        } else {
            query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        }
        var list = this.getMongoTemplate().find(query, getClassT());
        List<ResponseT> dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }


    protected Class<TEntity> getClassT() {
        return (Class<TEntity>) ((ParameterizedType) getClass().getGenericSuperclass())
                .getActualTypeArguments()[0];
    }
}
