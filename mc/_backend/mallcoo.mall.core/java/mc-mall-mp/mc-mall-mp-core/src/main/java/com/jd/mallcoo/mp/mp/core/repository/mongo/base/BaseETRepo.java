package com.jd.mallcoo.mp.mp.core.repository.mongo.base;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

import java.time.LocalDateTime;

/**
 * 基础实体仓库基类
 * 对应 .NET: BaseETRepo<TEntity, TKey>
 * 
 * @param <TEntity> 实体类型
 * @param <TKey>    主键类型
 */
public abstract class BaseETRepo<TEntity extends BaseCommonEntity, TKey>
        extends SPMallBaseRepository<TEntity, TKey> implements IBaseETRepo {

    public void insert(BaseCommonEntity entity, Long userID, String userName, LocalDateTime createTime, boolean acknowledged) {
        LocalDateTime now = createTime != null ? createTime : LocalDateTime.now();
        entity.setCreateTime(now);
        entity.setCreatorID(userID);
        entity.setCreator(userName);
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        
        @SuppressWarnings("unchecked")
        TEntity tEntity = (TEntity) entity;
        insert(tEntity);
    }

    public void insert(BaseCommonEntity entity, Long userID, String userName) {
        insert(entity, userID, userName, null, false);
    }

    public void update(BaseCommonEntity entity, Object entityOld, Long userID, String userName, LocalDateTime updateTime, boolean acknowledged) {
        LocalDateTime now = updateTime != null ? updateTime : LocalDateTime.now();
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        
        @SuppressWarnings("unchecked")
        TKey id = (TKey) entity.getId();
        @SuppressWarnings("unchecked")
        TEntity tEntity = (TEntity) entity;
        update(id, tEntity);
    }

    public void update(BaseCommonEntity entity, Object entityOld, Long userID, String userName) {
        update(entity, entityOld, userID, userName, null, false);
    }

    public void updateOne(BaseCommonEntity entity, Object entityOld, Long userID, String userName) {
        try {
            if (entity.getId() != null && entity.getId() > 0) {
                update(entity, entityOld, userID, userName);
            } else {
                insert(entity, userID, userName);
            }
        } catch (Exception ex) {
            insert(entity, userID, userName);
        }
    }

    public void delete(Long ID, Long userID, String userName) {
        Criteria criteria = Criteria.where("ID").is(ID).and("Status").ne(Status.Deleted.getCode());
        Query query = Query.query(criteria);
        TEntity entity = getMongoTemplate().findOne(query, getEntityClass());
        if (entity == null) {
            return;
        }

        Object entityOld = entity;
        entity.setStatus(Status.Deleted.getCode());
        update(entity, entityOld, userID, userName);
    }

    public TEntity getOne(Long ID) {
        Criteria criteria = Criteria.where("_id").is(ID).and("Status").ne(Status.Deleted.getCode());
        Query query = Query.query(criteria);
        return super.get(query);
    }
}
