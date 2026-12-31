package com.jd.mallcoo.custom.core.repository.mongo;

import java.lang.reflect.ParameterizedType;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.function.ToDoubleFunction;

import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.PageModel;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;

import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.ss.formula.functions.T;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationOperation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.query.UpdateDefinition;
import org.springframework.stereotype.Repository;
import org.springframework.data.domain.Sort;

public class BaseRepository<T extends BaseEntity> implements  IRepository<T> {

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

    // region 创建执行语句
    protected Query createQuery(T entity) {
        if (entity.getChangeMap().containsKey("id")) {
            Criteria criteria = Criteria.where(DBConsts.ID).is(entity.getId());
            criteria = setIsdel(criteria);
            return new Query(criteria);
        }
        return null;
    }

    protected <T2 extends BaseMallIdEntity> Query createQueryMallid(T2 entity) {
        if (entity.getMallid() != null && entity.getMallid() > 0) {
            Criteria criteria = Criteria.where("MallID").is(entity.getMallid());
            criteria = setIsdel(criteria);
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
//        return criteria.and("IsDel").ne(true);
    }
    // endregion

    // region 查询数据

    /**
     * 根据id查询数据
     *
     * @param t
     * @return
     */
    @Override
    public T queryById(T t) {
        var query = createQuery(t);
        if (query == null) {
            return null;
        }
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var entity = mongoTemplate.findOne(query, t.getClass());
            if (entity != null) {
                return (T) entity;
            }
        }
        finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
        return null;
    }

    /**
     * 根据id查询数据
     *
     * @param id
     * @return
     */
    @Override
    public T queryById(long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        return queryOne(criteria);
    }

    /**
     * 根据mallid查询数据
     *
     * @param <T2>
     * @param t
     * @return
     */
    @Override
    public <T2 extends BaseMallIdEntity> T2 queryByMallId(T2 t) {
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
    @Override
    public T queryOneByMallId(long mallid) {
        Criteria criteria = Criteria.where("MallID").is(mallid);
        return queryOne(criteria);
    }

    @Override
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

    @Override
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
    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T,ResponseT> fun) {
        ISortFunction sort=null;
        if (sortPropertyName != null && StringUtils.isNotEmpty(sortPropertyName)) {
            sort=x->x.with(Sort.by(Sort.Direction.DESC, sortPropertyName));
        } else {
            sort=x->x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        }
        return getPage(pageIndex,pageSize,criteria,clazz,sort,fun);
//        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T,ResponseT> fun) {
        return getPage(page.getPageIndex(), page.getPageSize(), criteria, clazz, sortPropertyName,fun);
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,Class<ResponseT> clazz) {
        return getPage(page,criteria,clazz,"",null);
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,Class<ResponseT> clazz, String sortPropertyName) {
        return getPage(page, criteria, clazz, sortPropertyName,null);
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,Class<ResponseT> clazz, ISortFunction sort) {
        return getPage(page.getPageIndex(),page.getPageSize(), criteria, clazz, sort,null);
    }

    /**
     * 根据条件查询列表数据
     *
     * @param criteria
     * @return
     */
    @Override
    public List<T> query(Criteria criteria) {
        return query(criteria, query -> query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID)));
    }
    @Override
    public List<T> query(Criteria criteria,ISortFunction sort){
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        query=sort.result(query);
        return query(query);
    }

    @Override
    public List<T> query() {
        var criteria = setIsdel(null);
        Query query = new Query(criteria);
        return query(query,x->x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID)));
    }



    /**
     * 根据条件查询列表数据
     *
     * @param query
     * @return
     */
    @Override
    public List<T> query(Query query) {
        return mongoTemplate.find(query, getClassT());
    }
    @Override
    public List<T> query(Query query,ISortFunction sort){
        if(sort!=null){
            query=sort.result(query);
        }
        return query(query);
    }


    /**
     * 根据条件查询数据并转换成指定类型
     *
     * @param <T2>
     * @param criteria
     * @param clazz
     * @return
     */
    @Override
    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz) {
        return query(criteria,clazz,null);
    }
    @Override
    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T,T2> fun) {
        var list = query(criteria);
        var dto = ModelConverterUtil.toVos(list, clazz,fun);
        return dto;
    }
    @Override
    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T,T2> fun,ISortFunction sort) {
        var list = query(criteria,sort);
        var dto = ModelConverterUtil.toVos(list, clazz,fun);
        return dto;
    }

    /**
     * 根据条件查询单条数据
     *
     * @param criteria
     * @return
     */
    @Override
    public T queryOne(Criteria criteria) {
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, getClassT());
    }

    /**
     * 根据条件查询单条数据
     * 多条情况，固定查询最早一条
     */
    public T queryOneSortId(Criteria criteria) {
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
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
        criteria = setIsdel(criteria);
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
    }

    @Override
    public List<T> queryById(long mallid, List<Long> ids) {
        Criteria criteria = Criteria.where("MallID").is(mallid).and(DBConsts.ID).in(ids);
        return query(criteria);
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

    // endregion

    // region 更新操作
    @Override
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
    public Boolean delById(Long id){
        Criteria where=Criteria.where("_id").is(id);
        Update update = new Update();
        update.set("IsDel",true);
        mongoTemplate.upsert(new Query(where),update,getClassT());
        return true;
    }

    @Override
    public Boolean updateById(T t) {
        var query = createQuery(t);
        var update = createUpdate(t);
        if (query == null || update == null) {
            return false;
        }
        mongoTemplate.upsert(query, update, t.getClass());
        return true;
    }

    private void clearEntityChangeMap(T t) {
        t.getChangeMap().clear();
        t.getChangeMap().put("id", t.getId());
    }

    @Override
    public T saveEntity(T t) {
        try {
            t.setUpdateTime(LocalDateTime.now());
            if (t.getId() > 0) {
                if (updateById(t)) {
                    return queryById(t);
                }
                return null;
            } else {
                t.setCreateTime(LocalDateTime.now());
                t.setIsDel(false);
                t= mongoTemplate.insert(t);
                return t;
            }
        } finally {
            clearEntityChangeMap(t);
        }

    }

    @Override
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
        var query = Query.query(criteria);
        var update = Update.update("BizStatus", 1).unset("CGLIB$BOUND").unset("CGLIB$CALLBACK_0");
        mongoTemplate.updateMulti(query, update, getClassT());
        return true;
    }

    @Override
    public T findAndModify(Query query, UpdateDefinition update, FindAndModifyOptions options, Class<T> entityClass) {
        return mongoTemplate.findAndModify(query,update,options,entityClass);
    }

    @Override
    public MongoTemplate getTemplate() {
        return mongoTemplate;
    }

    // endregion
}
