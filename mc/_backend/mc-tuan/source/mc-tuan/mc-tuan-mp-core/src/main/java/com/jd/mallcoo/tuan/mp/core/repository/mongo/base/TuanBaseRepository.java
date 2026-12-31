package com.jd.mallcoo.tuan.mp.core.repository.mongo.base;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.util.Assert;
import org.springframework.util.ObjectUtils;
import org.springframework.util.ReflectionUtils;

import java.lang.reflect.Field;
import java.util.List;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
public class TuanBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {
    public static final String ID = "_id";
    public static final String MallId = "MallId";
    public static final String BizStatus = "BizStatus";
    public static final String Status = "Status";
    public static final String Updator = "Updator";
    public static final String UpdatorID = "UpdatorID";
    public static final String UpdateTime = "UpdateTime";
    public static final String CreateTime = "CreateTime";
    public static final String Creator = "Creator";
    public static final String CreatorID = "CreatorID";

    @Autowired
    public void initRepo(@Qualifier("tuanMongoProperties") MongoProperties mongoProperties, @Qualifier("tuanMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }

    /**
     * 获取所有状态为NORMAL的实体列表
     * @return 实体列表
     */
    public List<TEntity> getList() {
        return super.getList(new Query(Criteria.where(BizStatus).is(BizStatusEnum.NORMAL.getCode())));
    }

    /**
     * 根据主键获取实体对象
     * @param id 主键值
     * @return 实体对象
     */
    public TEntity getById(TKey id) {
        //return super.get(new Query(Criteria.where(BizStatus).is(BizStatusEnum.NORMAL.getCode()).and(ID).is(id)));
        return super.get(new Query(Criteria.where(ID).is(id)));
    }

    /**
     * 检查指定ID的实体是否存在且状态为正常。
     * @param id 要检查的实体ID
     * @return 如果实体存在且状态为正常，则返回true；否则返回false
     */
    public boolean exists(TKey id) {
        return super.exist(new Query(Criteria.where(BizStatus).is(BizStatusEnum.NORMAL.getCode())
                .and(ID).is(id)));
    }

    /**
     * 保存或更新实体对象。空值字段会unset。
     * @param entity 要保存或更新的实体对象。
     * @return 如果实体对象是新建的，返回 true；如果实体对象已存在并被更新，返回 true；否则返回 false。
     */
    public boolean saveOrUpdate(TEntity entity) {
        if (entity != null) {
            try {
                Object idValue = checkId(entity);
                if (idValue == null) {
                    insert(entity);
                } else if (idValue instanceof Number numId && numId.longValue() <= 0) {
                    insert(entity);
                } else {
                    // 直接使用save方法，它会根据ID是否存在自动决定插入或更新
                    getMongoTemplate().save(entity);
                }
                return true;
            } catch (Exception e) {
                return false;
            }
        }
        return false;
    }

    /**
     * 根据主键更新实体。空值字段会unset。
     * @param entity 要更新的实体对象。
     * @return 更新后的实体对象。
     */
    public boolean updateById(TEntity entity) {
        if (entity != null) {
            Object idValue = checkId(entity);
            return getMongoTemplate().findAndReplace(Query.query(Criteria.where(ID).is(idValue)), entity) != null;
        }
        return false;
    }

    private boolean updateById(TEntity entity, TKey id) {
        if (entity != null && id != null) {
            return getMongoTemplate().findAndReplace(Query.query(Criteria.where(ID).is(id)), entity) != null;
        }
        return false;
    }

    /**
     * 根据主键删除一条记录，实际上是将 BizStatus 字段更新为已删除状态。
     * @param id 主键值
     * @return 是否删除成功
     */
    public boolean delById(TKey id) {
        Update update = new Update().set(BizStatus, BizStatusEnum.DELETED.getCode());
        return updateOne(id, update).getModifiedCount() > 0;
    }


    private static <TEntity> Object checkId(TEntity entity) {
        Field field = ReflectionUtils.findField(entity.getClass(), "id");
        Assert.notNull(field, "ID field not found in entity class: " + entity.getClass().getName());
        ReflectionUtils.makeAccessible(field);
        Object idValue = ReflectionUtils.getField(field, entity);
        Assert.notNull(idValue, "ID value must not be null for entity update");
        return idValue;
    }
}
