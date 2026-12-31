package com.jd.mallcoo.custom.core.repository.mongo;

import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.PageModel;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import com.mongodb.ReadPreference;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationOperation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.query.UpdateDefinition;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.lang.reflect.ParameterizedType;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.function.ToDoubleFunction;
import java.util.function.ToLongFunction;

@Repository
public class BaseIDRepository<T extends BaseIDEntity> implements  IRepository<T> {

    private Class<T> classT;

    protected Class<T> getClassT() {
        if (classT == null) {
            classT = (Class<T>) ((ParameterizedType) getClass().getGenericSuperclass())
                    .getActualTypeArguments()[0];
        }
        return classT;
    }

    @Autowired
    protected MongoTemplate mongoTemplate;
    private Criteria setIsdel(Criteria criteria) {
        if (criteria == null) {
            return Criteria.where("IsDel").ne(true);
        }
        if(criteria.getCriteriaObject().containsKey("IsDel")) {
            return criteria;
        }
        return criteria.and("IsDel").ne(true);
//        if (criteria == null) {
//            return Criteria.where("IsDel").ne(true);
//        }
//        // 合并条件，避免重复添加相同字段的条件
//        Criteria combinedCriteria = new Criteria().andOperator(
//                criteria,
//                Criteria.where("IsDel").ne(true)// 这里添加你的额外条件
//        );
//        return combinedCriteria;
    }
    // region 创建执行语句
    protected Query createQuery(T entity) {
        if (entity.getChangeMap().containsKey("id")) {
            Criteria criteria = Criteria.where(DBConsts.ID).is(entity.getId());
            criteria=setIsdel(criteria);
            return new Query(criteria);
        }
        return null;
    }

    protected <T2 extends BaseIDEntity> Query createQueryMallid(T2 entity) {
        if (entity.getMallid() != null && entity.getMallid() > 0) {
            Criteria criteria = Criteria.where("MallID").is(entity.getMallid());
            criteria=setIsdel(criteria);
            return new Query(criteria);
        }
        return null;
    }

    protected Update createUpdate(T entity) {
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
    // endregion

    // region 查询数据
    /**
     * 根据id查询数据
     *
     * @paramt
     * @return
     */
    public T queryById(T t) {
        var query = createQuery(t);
        if (query == null) {
            return null;
        }
        var entity = mongoTemplate.findOne(query, t.getClass());
        if (entity != null) {
            return (T) entity;
        }
        return null;
    }

    /**
     * 根据id查询数据
     *
     * @param id
     * @return
     */
    public T queryById(long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        return queryOne(criteria);
    }

    @Override
    public <T2 extends BaseMallIdEntity> T2 queryByMallId(T2 t) {
        return null;
    }

    /**
     * 根据mallid查询数据
     *
     * @param <T2>
     * @param t
     * @return
     */
    public <T2 extends BaseIDEntity> T2 queryByMallId(T2 t) {
        var query = createQueryMallid(t);
        if (query == null) {
            return null;
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var entity = mongoTemplate.findOne(query, t.getClass());
        if (entity != null) {
            return (T2) entity;
        }
        return null;

    }


    /**
     * 根据商场id查询一条数据
     *
     * @param mallid
     * @return
     */
    public T queryOneByMallId(long mallid) {
        Criteria criteria = Criteria.where("MallID").is(mallid);
        return queryOne(criteria);
    }
    public List<T> queryByMallId(long mallid) {
        Criteria criteria = Criteria.where("MallID").is(mallid);
        return query(criteria);
    }
    /**
     * 分页查询数据
     *
     * @param <ResponseT>
     * @param pageIndex
     * @param pageSize
     * @param criteria
     * @param clazz
     * @return
     */

    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria, Class<ResponseT> clazz, ISortFunction sort, AdviceConvert<T,ResponseT> fun) {
        setIsdel(criteria);
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        var list = query(query,sort);
        List<ResponseT> dto=new ArrayList<>();
        if(fun==null){
            dto = ModelConverterUtil.toVos(list, clazz);
        }else {
            dto = ModelConverterUtil.toVos(list, clazz,fun);
        }
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T, ResponseT> fun) {
        return null;
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T, ResponseT> fun) {
        return null;
    }

    /**
     * 分页查询数据
     *
     * @param <ResponseT>
     * @param pageIndex
     * @param pageSize
     * @param criteria
     * @param clazz
     * @return
     */

    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,Class<ResponseT> clazz, ISortFunction sort) {
        setIsdel(criteria);
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        query=sort.result(query);
        var list = mongoTemplate.find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }
    /**
     * 分页查询数据
     *
     * @param <ResponseT>
     * @param pageIndex
     * @param pageSize
     * @param criteria
     * @param clazz
     * @return
     */
    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,
                                                Class<ResponseT> clazz) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var list = mongoTemplate.find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,
                                                Class<ResponseT> clazz) {
        return getPage(page.getPageIndex(), page.getPageSize(), criteria, clazz);
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName) {
        return null;
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, ISortFunction sort) {
        return null;
    }

    /**
     * 根据条件查询列表数据
     *
     * @param criteria
     * @return
     */
    public List<T> query(Criteria criteria) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return mongoTemplate.find(query, getClassT());
    }

    public List<T> query(Criteria criteria, boolean primaryPreferred) {
        if(!primaryPreferred)
            return query(criteria);
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.find(query, getClassT());
        }
        finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    @Override
    public List<T> query(Criteria criteria, ISortFunction sort) {
        return null;
    }

    @Override
    public List<T> query() {
        return null;
    }

    /**
     * 根据条件查询数据并转换成指定类型
     *
     * @param <T2>
     * @param criteria
     * @param clazz
     * @return
     */
    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz) {
        var list = query(criteria);
        var dto = ModelConverterUtil.toVos(list, clazz);
        return dto;
    }

    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T,T2> fun) {
        if(fun!=null){
            var list = query(criteria);
            var dto = ModelConverterUtil.toVos(list, clazz,fun);
            return dto;
        }
        return query(criteria,clazz);
    }

    @Override
    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T, T2> fun, ISortFunction sort) {
        return null;
    }

    /**
     * 根据条件查询列表数据
     *
     * @param query
     * @return
     */
    public List<T> query(Query query) {
        return mongoTemplate.find(query, getClassT());
    }
    public List<T> query(Query query,ISortFunction sort){
        if(sort!=null){
            query=sort.result(query);
        }
        return query(query);
    }
    /**
     * 根据条件查询单条数据
     *
     * @param criteria
     * @return
     */
    public T queryOne(Criteria criteria) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, getClassT());
    }

    @Override
    public T queryOne(Criteria criteria,boolean primaryPreferred) {
        if(!primaryPreferred)
            return queryOne(criteria);
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(query, getClassT());
        }
        finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    @Override
    public T queryOne(Criteria criteria, ISortFunction sort) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        if(sort!=null){
            query=sort.result(query);
        }
        return mongoTemplate.findOne(query, getClassT());
    }

    /**
     * 根据条件查询条数
     *
     * @param criteria
     * @return
     */
    @Override
    public long count(Criteria criteria) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        return mongoTemplate.count(query, getClassT());
    }
    @Override
    public long count(Criteria criteria, boolean primaryPreferred){
        if(!primaryPreferred)
            return count(criteria);

        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.count(query, getClassT());
        }
        finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    @Override
    public Double sum(Criteria criteria, String sumField, ToDoubleFunction<? super T> mapper, String... groupField) {
        criteria = setIsdel(criteria);
        List<AggregationOperation> operations = new ArrayList<>();
        operations.add(Aggregation.match(criteria));
        operations.add(Aggregation.group(groupField).sum(sumField).as(sumField));
        Aggregation aggregation = Aggregation.newAggregation(operations);
        var ouyputType = mongoTemplate.aggregate(aggregation, getClassT(), getClassT());
        var list = ouyputType.getMappedResults();
        return list.stream().mapToDouble(mapper).sum();
//        return null;
    }

    public Long sum(Criteria criteria, String sumField, ToLongFunction<? super T> mapper, String... groupField) {
        criteria = setIsdel(criteria);
        List<AggregationOperation> operations = new ArrayList<>();
        operations.add(Aggregation.match(criteria));
        operations.add(Aggregation.group(groupField).sum(sumField).as(sumField));
        Aggregation aggregation = Aggregation.newAggregation(operations);
        var ouyputType = mongoTemplate.aggregate(aggregation, getClassT(), getClassT());
        var list = ouyputType.getMappedResults();
        return list.stream().mapToLong(mapper).sum();
    }


    public List<T> queryById(long mallid, List<Long> ids){
        // Criteria criteria = Criteria.where("MallID").is(mallid).and(DBConsts.ID).all(ids);
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids);
        return query(criteria);
    }

    // endregion

    // region 更新操作
    public Boolean delById(T t) {
        var query = createQuery(t);
        if (query == null) {
            return false;
        }
        t.setIsDel(true);
        mongoTemplate.upsert(query, createUpdate(t), t.getClass());
        return true;
    }

    @Override
    public Boolean delById(Long id) {
        Criteria where=Criteria.where("_id").is(id);
        Update update = new Update();
        update.set("IsDel",true);
        mongoTemplate.upsert(new Query(where),update,getClassT());
        return true;
    }

    /**
     * 批量删除
     * @param ids
     * @return
     */
    public Boolean delByIds(List<Long> ids, int batchSize) {
        if (ids == null || ids.isEmpty()) {
            return true;
        }
        Update update = new Update();
        update.set("IsDel", true);
        if(batchSize <= 0){
            batchSize = 100;
        }
        for (int i = 0; i < ids.size(); i += batchSize) {
            List<Long> batchIds = ids.subList(i, Math.min(i + batchSize, ids.size()));
            Criteria where = Criteria.where("_id").in(batchIds);
            Query query = new Query(where).limit(batchSize);
            mongoTemplate.updateMulti(query, update, getClassT());
        }
        return true;
    }

    public Boolean updateById(T t) {
        var query = createQuery(t);
        var update = createUpdate(t);
        if (query == null || update == null) {
            return false;
        }
        mongoTemplate.upsert(query, update, t.getClass());
        return true;
    }
    public Boolean updateBath(Criteria criteria, T t) {
        try {
            criteria = setIsdel(criteria);
            Query query = new Query(criteria);
            var update = createUpdate(t);
            mongoTemplate.updateMulti(query, update, t.getClass());
            return true;
        } catch (Exception exception) {
            return false;
        } finally {
            clearEntityChangeMap(t);
        }
    }

    @Override
    public Boolean changeKey(Criteria criteria) {
        return null;
    }

    @Override
    public T findAndModify(Query query, UpdateDefinition update, FindAndModifyOptions options, Class<T> entityClass) {
        return mongoTemplate.findAndModify(query,update,options,entityClass);
    }

    @Override
    public MongoTemplate getTemplate() {
        return mongoTemplate;
    }

    @Override
    public Boolean updateFieldsById(Long id, Map<String, Object> fields) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        fields.forEach((key, val) -> {
            if (!key.equals("id")) {
                update.set(key, val);
            }
        });
        mongoTemplate.updateFirst(new Query(criteria),update, getClassT());
        return true;
    }

    private void clearEntityChangeMap(T t) {
        t.getChangeMap().clear();
        t.getChangeMap().put("id", t.getId());
    }

    public T saveEntity(T t) {
        try {
            t.setUpdateTime(LocalDateTime.now());
            if (t.getId() > 0) {
                if (updateById(t)) {
                    return t;
                }
                return null;
            } else {
                t.setCreateTime(LocalDateTime.now());
                t.setIsDel(false);
                return mongoTemplate.insert(t);
            }

        } finally {
            clearEntityChangeMap(t);
        }

    }


    private void clearEntityChangeMaps(List<T> entities) {
        for (T t : entities) {
            t.getChangeMap().clear();
            t.getChangeMap().put("id", t.getId());
        }
    }

    /**
     * 批量插入
     * @param entities
     */
    public void saveEntities(List<T> entities, int batchSize) {
        try {
            if(batchSize <= 0){
                batchSize = 100;// 设置每个批量操作的大小
            }
            for (int i = 0; i < entities.size(); i += batchSize) {
                List<T> batchEntities = entities.subList(i, Math.min(i + batchSize, entities.size()));
                List<T> insertEntities = new ArrayList<>();
                for (T t : batchEntities) {
                    t.setUpdateTime(LocalDateTime.now());
                    if (t.getId() > 0) {
                        if (updateById(t)) {
                            // 如果更新成功，继续处理下一个实体
                            continue;
                        }
                        // 如果更新失败，继续下一个
                        continue;
                    } else {
                        t.setCreateTime(LocalDateTime.now());
                        t.setIsDel(false);
                        insertEntities.add(t);
                    }
                }
                // 执行批量插入操作
                if(!CollectionUtils.isEmpty(insertEntities)){
                    mongoTemplate.insertAll(insertEntities);
                }
            }
        } finally {
            // 清除实体变更映射
            clearEntityChangeMaps(entities);
        }
    }
    // endregion

}
