package com.jd.mallcoo.custom.mpcore.repository.mongo;


import java.lang.reflect.ParameterizedType;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.ToDoubleFunction;

import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.PageModel;
import com.jd.mallcoo.custom.mp.contract.base.PagerV2;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.mp.contract.base.Pager;

import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityChannel;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationOperation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.data.domain.Sort;



public class BaseRepository<T extends BaseEntity> implements IRepository<T> {

    public BaseRepository(Class<T> classT) {
        this.classT = classT;
    }
    public BaseRepository() {
    }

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
        return createQuery(entity,true);
    }
    protected Query createQuery(T entity,Boolean setDel) {
        if (entity.getChangeMap().containsKey("id")) {
            Criteria criteria = Criteria.where(DBConsts.ID).is(entity.getId());
            if(setDel){
                criteria = setIsdel(criteria);
            }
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
    @Override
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
    @Override
    public T queryById(long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        return queryOne(criteria);
    }

    @Override
    public T queryByIdAndMallId(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId);
        return queryOne(criteria);
    }

    @Override
    public T queryById(long id, boolean primaryPreferred) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        return queryOne(criteria, primaryPreferred);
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
    public <ResponseT> com.jd.mallcoo.custom.mp.contract.base.Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T,ResponseT> fun) {
        setIsdel(criteria);
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        if (sortPropertyName != null && StringUtils.isNotEmpty(sortPropertyName)) {
            query.with(Sort.by(Sort.Direction.DESC, sortPropertyName));
        } else {
            query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        }
        var list = mongoTemplate.find(query, getClassT());
        List<ResponseT> dto=new ArrayList<>();
        if(fun==null){
            dto = ModelConverterUtil.toVos(list, clazz);
        }else {
            dto = ModelConverterUtil.toVos(list, clazz,fun);
        }
        return new com.jd.mallcoo.custom.mp.contract.base.Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    @Override
    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Query query, Class<ResponseT> clazz, AdviceConvert<T, ResponseT> fun) {
        query.addCriteria(Criteria.where("IsDel").ne(true));
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        var list = query(query);
        List<ResponseT> dto=new ArrayList<>();
        if(fun==null){
            dto = ModelConverterUtil.toVos(list, clazz);
        }else {
            dto = ModelConverterUtil.toVos(list, clazz,fun);
        }
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }


    @Override
    public <ResponseT> com.jd.mallcoo.custom.mp.contract.base.Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T,ResponseT> fun) {
        return getPage(page.getPageIndex(), page.getPageSize(), criteria, clazz, sortPropertyName,fun);
    }

    @Override
    public <ResponseT> com.jd.mallcoo.custom.mp.contract.base.Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz) {
        return getPage(page,criteria,clazz,"",null);
    }

    @Override
    public <ResponseT> com.jd.mallcoo.custom.mp.contract.base.Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName) {
        return getPage(page, criteria, clazz, sortPropertyName,null);
    }

    public <ResponseT> com.jd.mallcoo.custom.mp.contract.base.Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,
                                                                                       Class<ResponseT> clazz) {
        return getPage(new PageModel(){{setPageIndex(pageIndex);setPageSize(pageSize);}},criteria,clazz);
    }

    public <ResponseT> com.jd.mallcoo.custom.mp.contract.base.Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,
                                                                                       Class<ResponseT> clazz, String sortPropertyName) {
        return getPage(new PageModel(){{setPageIndex(pageIndex);setPageSize(pageSize);}},criteria,clazz,sortPropertyName);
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
        orders.add(Sort.Order.desc(DBConsts.ID));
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
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var list = mongoTemplate.find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    public <ResponseT> PagerV2<ResponseT> getPageInfoV2(int pageIndex, int pageSize, Criteria criteria,
                                                        Class<ResponseT> clazz) {
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var list = mongoTemplate.find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new PagerV2<>(pageIndex, pageSize, totalCount, dto, null);
    }



    @Override

    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,Class<ResponseT> clazz, ISortFunction sort, AdviceConvert<T,ResponseT> fun) {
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
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return mongoTemplate.find(query, getClassT());
    }

    public List<T> query(Criteria criteria, boolean primaryPreferred) {
        if(!primaryPreferred)
            return query(criteria);

        criteria = setIsdel(criteria);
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
    public List<T> query(Query query,ISortFunction sort) {
        if(sort!=null){
            query=sort.result(query);
        }
        return query(query);
    }

    @Override
    public List<T> query(Query query, ISortFunction sort, boolean primaryPreferred) {
        if(sort!=null){
            query=sort.result(query);
        }
        if(!primaryPreferred)
            return query(query);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return query(query);
        }
        finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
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

    @Override
    public Boolean exist(Criteria criteria) {
        criteria = setIsdel(criteria);
        Query query = new Query(criteria);
        return mongoTemplate.exists(query, getClassT());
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

    /**
     * 查询 包含删除数据
     */
    public T queryDel(Criteria criteria) {
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, getClassT());
    }

    @Override
    public T queryOne(Criteria criteria, boolean primaryPreferred) {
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
    public Boolean delById(Long id){
        Criteria where=Criteria.where("_id").is(id);
        Update update = new Update();
        update.set("IsDel",true);
        mongoTemplate.upsert(new Query(where),update,getClassT());
        return true;
    }

    public Boolean updateById(T t) {
        var query = createQuery(t,false);
        var update = createUpdate(t);
        if (query == null || update == null) {
            return false;
        }
        mongoTemplate.upsert(query, update, t.getClass());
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
    public Boolean changeKey(Criteria criteria) {
        var query = Query.query(criteria);
        var update = Update.update("BizStatus", 1).unset("CGLIB$BOUND").unset("CGLIB$CALLBACK_0");
        mongoTemplate.updateMulti(query, update, getClassT());
        return true;
    }

    @Override
    public void batchSaveEntity(List<T> ts) {
         mongoTemplate.insertAll(ts);
    }

    // endregion

    public T findAndUpdate(T t){
        try {
            t.setUpdateTime(LocalDateTime.now());
            if (t.getId() > 0) {
                var query = createQuery(t);
                var update = createUpdate(t);
                if (query == null || update == null) {
                    return t;
                }
                FindAndModifyOptions options = new FindAndModifyOptions();
                options.returnNew(true);
                return mongoTemplate.findAndModify(query, update, options, getClassT());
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
    public void update(Query query, Update update) {
        mongoTemplate.updateFirst(query,update,getClassT());
    }

    @Override
    public T findOneAndUpdate(Criteria criteria,Update update,boolean isInsert) {
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(isInsert);
        return mongoTemplate.findAndModify(new Query(criteria),update,options,getClassT());
    }
    //endregion
}



//@Repository
//public class BaseRepository<T extends BaseEntity> {
//    private Class<T> classT;
//
//    protected Class<T> getClassT() {
//        if (classT == null) {
//            classT = (Class<T>) ((ParameterizedType) getClass().getGenericSuperclass())
//                    .getActualTypeArguments()[0];
//        }
//        return classT;
//    }
//
//    @Autowired
//    protected MongoTemplate mongoTemplate;
//
//    protected Query createQuery(T entity) {
//        if (entity.getChangeMap().containsKey("id")) {
//            Criteria criteria = Criteria.where(DBConsts.ID).is(entity.getId());
//            criteria.and("IsDel").is(false);
//            return new Query(criteria);
//        }
//        return null;
//    }
//
//
//
//    protected Update createUpdate(T entity) {
//        if ((entity.getChangeMap().containsKey(DBConsts.ID) && entity.getChangeMap().size() == 1)
//                || entity.getChangeMap().size() == 0) {
//            return null;
//        }
//        Update update = new Update();
//        entity.getChangeMap().forEach((key, val) -> {
//            if (key != "id") {
//                update.set(key, val);
//            }
//        });
//        return update;
//    }
//
//    public T queryById(T t) {
//        return queryById(t.getId());
//    }
//    public T queryById(Long id) {
//        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
//        criteria.and("IsDel").is(false);
//       return  (T) mongoTemplate.findOne(new Query(criteria), getClassT());
//    }
//
//    public Boolean delById(T t) {
//        var query = createQuery(t);
//        if (query == null) {
//            return false;
//        }
//        t.setIsDel(true);
//        mongoTemplate.upsert(query, createUpdate(t), t.getClass());
//        return true;
//    }
//
//    public Boolean updateById(T t) {
//        var query = createQuery(t);
//        var update = createUpdate(t);
//        if (query == null || update == null) {
//            return false;
//        }
//        mongoTemplate.upsert(query, update, t.getClass());
//        return true;
//    }
//
//    public T saveXADYCMemberDiscount(T t) {
//        if (t.getId() > 0) {
//            if (updateById(t)) {
//                return t;
//            }
//            return null;
//        } else {
//            return mongoTemplate.insert(t);
//        }
//
//    }
//
//    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,
//            Class<ResponseT> clazz) {
//        criteria.and("IsDel").is(false);
//        Query query = new Query(criteria);
//        long totalCount = mongoTemplate.count(query, getClassT());
//        if (pageIndex > 0) {
//            query.skip((pageIndex - 1) * pageSize);
//            query.limit(pageSize);
//        }
//        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
//        var list = mongoTemplate.find(query, getClassT());
//        var dto = ModelConverterUtil.toVos(list, clazz);
//        return new Pager<>(pageIndex, pageSize, totalCount, dto);
//    }
//
//    public <ResponseT> Pager<ResponseT> getPageInfo(int pageIndex, int pageSize, Criteria criteria,
//                                                Class<ResponseT> clazz) {
//        Query query = new Query(criteria);
//        long totalCount = mongoTemplate.count(query, getClassT());
//        if (pageIndex > 0) {
//            query.skip((pageIndex - 1) * pageSize);
//            query.limit(pageSize);
//        }
//        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
//        var list = mongoTemplate.find(query, getClassT());
//        var dto = ModelConverterUtil.toVos(list, clazz);
//        return new Pager<>(pageIndex, pageSize, totalCount, dto);
//    }
//
//    public <ResponseT> Pager<ResponseT> getPageInfoSortByStatus(int pageIndex, int pageSize, Criteria criteria,
//                                                    Class<ResponseT> clazz) {
//        Query query = new Query(criteria);
//        long totalCount = mongoTemplate.count(query, getClassT());
//        if (pageIndex > 0) {
//            query.skip((pageIndex - 1) * pageSize);
//            query.limit(pageSize);
//        }
//        List<Sort.Order> orders = new ArrayList<>();
//        orders.add(Sort.Order.asc("ExamineStatus"));
//        orders.add(Sort.Order.desc(DBConsts.ID));
////        query.with(Sort.by(Sort.Direction.ASC, "ExamineStatus"));
//        query.with(Sort.by(orders));
//        var list = mongoTemplate.find(query, getClassT());
//        var dto = ModelConverterUtil.toVos(list, clazz);
//        return new Pager<>(pageIndex, pageSize, totalCount, dto);
//    }
//
//    public <ResponseT> PagerV2<ResponseT> getPageInfoV2(int pageIndex, int pageSize, Criteria criteria,
//                                                      Class<ResponseT> clazz) {
//        Query query = new Query(criteria);
//        long totalCount = mongoTemplate.count(query, getClassT());
//        if (pageIndex > 0) {
//            query.skip((pageIndex - 1) * pageSize);
//            query.limit(pageSize);
//        }
//        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
//        var list = mongoTemplate.find(query, getClassT());
//        var dto = ModelConverterUtil.toVos(list, clazz);
//        return new PagerV2<>(pageIndex, pageSize, totalCount, dto, null);
//    }
//
//    public List<T> query(Criteria criteria) {
//        criteria.and("IsDel").is(false);
//        Query query = new Query(criteria);
//        return mongoTemplate.find(query, getClassT());
//    }
//
//    public <T2> List<T2> query(Criteria criteria, Class<T2> clazz) {
//        var list = query(criteria);
//        var dto = ModelConverterUtil.toVos(list, clazz);
//        return dto;
//    }
//
//    /**
//     * 根据条件查询列表数据
//     *
//     * @param query
//     * @return
//     */
//    public List<T> query(Query query) {
//        return mongoTemplate.find(query, getClassT());
//    }
//
//    /**
//     * 根据条件查询单条数据
//     *
//     * @param criteria
//     * @return
//     */
//    public T queryOne(Criteria criteria) {
//        criteria.and("IsDel").is(false);
//        Query query = new Query(criteria);
//        return mongoTemplate.findOne(query, getClassT());
//    }
//
//    public long count(Criteria criteria) {
//        criteria.and("IsDel").is(false);
//        Query query = new Query(criteria);
//        return mongoTemplate.count(query, getClassT());
//    }
//
//}

