package com.jd.mallcoo.auto.repository;

import com.jd.mallcoo.auto.entity.IBaseEntity;
import com.jd.mallcoo.auto.utils.AdviceConvert;
import com.jd.mallcoo.auto.utils.ModelConverterUtil;
import com.jd.mallcoo.contract.PageModel;
import com.jd.mallcoo.contract.Pager;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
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
import org.springframework.util.ObjectUtils;

import javax.annotation.PreDestroy;
import java.lang.reflect.ParameterizedType;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.ToDoubleFunction;

public class BaseRepository<T extends IBaseEntity> {
    private static final Logger logger = LoggerFactory.getLogger(BaseRepository.class);
    public BaseRepository(Class<T> classT, String key) {
        this.classT = classT;
        this.key = key;
    }

    private Class<T> classT;
    private String key;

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
        return createQuery(entity, true);
    }

    protected Query createQuery(T entity, Boolean setDel) {
        if (entity.getChangeMap().containsKey("id")) {
            Criteria criteria = Criteria.where(this.key).is(entity.getIdVal());
            if (setDel) {
                criteria = setIsdel(criteria);
            }
            return new Query(criteria);
        }
        return null;
    }


    protected Update createUpdate(T entity) {
        if ((entity.getChangeMap().containsKey(this.key) && entity.getChangeMap().size() == 1)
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
//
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

    public T queryById(T t) {
        var query = createQuery(t);
        if (query == null) {
            return null;
        }
        var entity = mongoTemplate.findOne(query, getClassT());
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
        Criteria criteria = Criteria.where(this.key).is(id);
        return queryOne(criteria);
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

    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T, ResponseT> fun) {
        setIsdel(criteria);
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        if (sortPropertyName != null && !ObjectUtils.isEmpty(sortPropertyName)) {
            query.with(Sort.by(Sort.Direction.DESC, sortPropertyName));
        } else {
            query.with(Sort.by(Sort.Direction.DESC, this.key));
        }
        var list = mongoTemplate.find(query, getClassT());
        List<ResponseT> dto = new ArrayList<>();
        if (fun == null) {
            dto = ModelConverterUtil.toVos(list, clazz);
        } else {
            dto = ModelConverterUtil.toVos(list, clazz, fun);
        }
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }


    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T, ResponseT> fun) {
        return getPage(page.getPageIndex(), page.getPageSize(), criteria, clazz, sortPropertyName, fun);
    }


    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz) {
        return getPage(page, criteria, clazz, "", null);
    }


    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName) {
        return getPage(page, criteria, clazz, sortPropertyName, null);
    }

    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,
                                                Class<ResponseT> clazz) {
        return getPage(new PageModel() {{
            setPageIndex(pageIndex);
            setPageSize(pageSize);
        }}, criteria, clazz);
    }

    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,
                                                Class<ResponseT> clazz, String sortPropertyName) {
        return getPage(new PageModel() {{
            setPageIndex(pageIndex);
            setPageSize(pageSize);
        }}, criteria, clazz, sortPropertyName);
    }

    public <ResponseT> Pager<ResponseT> getPageInfoSortByStatus(int pageIndex, int pageSize, Criteria criteria,
                                                                Class<ResponseT> clazz) {
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        List<Sort.Order> orders = new ArrayList<>();
        orders.add(Sort.Order.asc("ExamineStatus"));
        orders.add(Sort.Order.desc(this.key));
//        query.with(Sort.by(Sort.Direction.ASC, "ExamineStatus"));
        query.with(Sort.by(orders));
        var list = mongoTemplate.find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    public <ResponseT> Pager<ResponseT> getPageInfo(int pageIndex, int pageSize, Criteria criteria,
                                                    Class<ResponseT> clazz) {
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        query.with(Sort.by(Sort.Direction.DESC, this.key));
        var list = mongoTemplate.find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }


    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria, Class<ResponseT> clazz, ISortFunction sort, AdviceConvert<T, ResponseT> fun) {
        setIsdel(criteria);
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        var list = query(query, sort);
        List<ResponseT> dto = new ArrayList<>();
        if (fun == null) {
            dto = ModelConverterUtil.toVos(list, clazz);
        } else {
            dto = ModelConverterUtil.toVos(list, clazz, fun);
        }
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, ISortFunction sort) {
        return getPage(page.getPageIndex(), page.getPageSize(), criteria, clazz, sort, null);
    }

    /**
     * 根据条件查询列表数据
     *
     * @param criteria
     * @return
     */

    public List<T> query(Criteria criteria) {
        return query(criteria, query -> query.with(Sort.by(Sort.Direction.DESC, this.key)));
    }

    public List<T> query(Criteria criteria, ISortFunction sort) {
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        query = sort.result(query);
        return query(query);
    }

    public List<T> query() {
        var criteria = setIsdel(null);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, this.key));
        return mongoTemplate.find(query, getClassT());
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


    public List<T> query(Query query, ISortFunction sort) {
        if (sort != null) {
            query = sort.result(query);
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

    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz) {
        return query(criteria, clazz, null);
    }

    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T, T2> fun) {
        var list = query(criteria);
        var dto = ModelConverterUtil.toVos(list, clazz, fun);
        return dto;
    }

    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T, T2> fun, ISortFunction sort) {
        var list = query(criteria, sort);
        var dto = ModelConverterUtil.toVos(list, clazz, fun);
        return dto;
    }

    /**
     * 根据条件查询单条数据
     *
     * @param criteria
     * @return
     */

    public T queryOne(Criteria criteria) {
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC,"_id"));
        return mongoTemplate.findOne(query, getClassT());
    }

    /**
     * 根据条件查询单条数据（读主库）
     *
     * @param criteria
     * @return
     */
    public T queryOneByPrimary(Criteria criteria) {
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC,"_id"));

        mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
        try {
            return mongoTemplate.findOne(query, getClassT());
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 根据条件查询条数
     *
     * @param criteria
     * @return
     */

    public long count(Criteria criteria) {
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        return mongoTemplate.count(query, getClassT());
    }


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


    // endregion

    // region 更新操作
    public Boolean delById(T t) {
        var query = createQuery(t);
        if (query == null) {
            return false;
        }
        t.setIsDel(true);
        mongoTemplate.upsert(query, createUpdate(t), getClassT());
        return true;
    }

    public Boolean delById(Long id) {
        Criteria where = Criteria.where("_id").is(id);
        Update update = new Update();
        update.set("IsDel", true);
        mongoTemplate.upsert(new Query(where), update, getClassT());
        return true;
    }


    public Boolean remove(Long id) {
        Criteria where = Criteria.where("_id").is(id);
        mongoTemplate.remove(new Query(where), getClassT());
        return true;
    }

    public Boolean updateById(T t) {
        var query = createQuery(t, false);
        var update = createUpdate(t);
        if (query == null || update == null) {
            return false;
        }
        mongoTemplate.upsert(query, update, getClassT());
        return true;
    }

    private void clearEntityChangeMap(T t) {
        var idval = t.getChangeMap().get("id");
        t.getChangeMap().clear();
        t.getChangeMap().put("id", idval);
    }

    public T saveEntity(T t) {
        try {
            t.setUpdateTime(LocalDateTime.now());
            if (t.isNew()) {
                t.setCreateTime(LocalDateTime.now());
                t.setIsDel(false);
                t = mongoTemplate.insert(t);
                return t;
            } else {
                if (updateById(t)) {
                    return queryById(t);
                }
                return null;
            }

        } catch (Exception ex) {
            System.out.println(ex);
            return null;
        } finally {
            clearEntityChangeMap(t);
        }

    }

    public Boolean updateBath(Criteria criteria, T t) {
        try {
            criteria = setIsdel(criteria);
            Query query = new Query(criteria);
            var update = createUpdate(t);
            mongoTemplate.updateMulti(query, update, getClassT());
            return true;
        } catch (Exception exception) {
            return false;
        } finally {
            clearEntityChangeMap(t);
        }
    }

    public Boolean changeKey(Criteria criteria) {
        var query = Query.query(criteria);
        var update = Update.update("BizStatus", 1).unset("CGLIB$BOUND").unset("CGLIB$CALLBACK_0");
        mongoTemplate.updateMulti(query, update, getClassT());
        return true;
    }

    public T findAndModify(Query query, UpdateDefinition update, FindAndModifyOptions options) {
        return mongoTemplate.findAndModify(query,update,options,getClassT() );
    }

    // endregion

}
