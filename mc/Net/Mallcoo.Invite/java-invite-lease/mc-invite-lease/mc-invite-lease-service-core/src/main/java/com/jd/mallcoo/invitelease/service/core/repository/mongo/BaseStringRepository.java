package com.jd.mallcoo.invitelease.service.core.repository.mongo;

import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseStringEntity;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.lang.reflect.ParameterizedType;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class BaseStringRepository<TEntity extends BaseStringEntity> extends MongoRepository<TEntity, String> {
    
    @Autowired
    public void initRepo(@Qualifier("InviteLeaseMongoTemplate") MongoTemplate mongoTemplate) { //, @Qualifier("InviteLeaseMongoSequece") MongoSequence sequence
        super.initRepository(mongoTemplate, null);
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


    /**
     * 保存实体（新增或更新）
     */
    public TEntity saveEntity(TEntity t) {
        try {
            t.setUpdateTime(LocalDateTime.now());
            if (StringUtils.isNotBlank(t.getId())) {
                if (updateById(t)) {
                    return queryById(t);
                }
                return null;
            } else {
                t.setCreateTime(LocalDateTime.now());
                t.setDel(false);
                t = this.getMongoTemplate().insert(t);
                return t;
            }
        } finally {
            t.getChangeMap().clear();
        }
    }

    /**
     * 根据实体ID查询
     */
    public TEntity queryById(TEntity t) {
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

    /**
     * 根据String类型ID查询
     */
    public TEntity queryById(String id) {
        var entity = this.getMongoTemplate().findOne(new Query(Criteria.where(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true)), getClassT());
        if (entity != null) {
            return (TEntity) entity;
        }
        return null;
    }

    /**
     * 根据条件查询单个实体
     */
    public TEntity queryOne(Criteria criteria) {
        var entity = this.getMongoTemplate().findOne(new Query(setIsDel(criteria)), getClassT());
        if (entity != null) {
            return (TEntity) entity;
        }
        return null;
    }

    /**
     * 根据查询条件查询列表
     */
    public List<TEntity> query(Query query) {
        return this.getList(query);
    }

    /**
     * 根据ID更新实体
     */
    public Boolean updateById(TEntity t) {
        var query = createQuery(t, false);
        var update = createUpdate(t);
        if (query == null || update == null) {
            return false;
        }
        this.getMongoTemplate().upsert(query, update, t.getClass());
        return true;
    }

    /**
     * 创建更新操作
     */
    protected Update createUpdate(TEntity entity) {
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

    /**
     * 创建查询条件（包含删除状态检查）
     */
    protected Query createQuery(TEntity entity) {
        return createQuery(entity, true);
    }

    /**
     * 创建查询条件
     */
    protected Query createQuery(TEntity entity, Boolean setDel) {
        if (entity.getChangeMap().containsKey("id")) {
            Criteria criteria = Criteria.where(DBConsts.ID).is(entity.getId());
            if (setDel) {
                criteria = setIsDel(criteria);
            }
            return new Query(criteria);
        }
        return null;
    }

    /**
     * 设置删除状态检查条件
     */
    private Criteria setIsDel(Criteria criteria) {
        if (criteria.getCriteriaObject().containsKey(DBConsts.IS_DEL)) {
            return criteria;
        }
        if (criteria == null) {
            return Criteria.where(DBConsts.IS_DEL).ne(true);
        }
        return criteria.and(DBConsts.IS_DEL).ne(true);
    }

    /**
     * 获取泛型类型
     */
    protected Class<TEntity> getClassT() {
        return (Class<TEntity>) ((ParameterizedType) getClass().getGenericSuperclass())
                .getActualTypeArguments()[0];
    }
}