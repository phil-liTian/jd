package com.jd.mallcoo.custom.mpcore.repository.mongo;

import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.PageModel;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.lang.reflect.ParameterizedType;
import java.util.ArrayList;
import java.util.List;

@Repository
public class BaseStringRepository<T extends BaseStringEntity> {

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
        if (entity.getChangeMap().containsKey("mallId")) {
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
     * @param t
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
     * @param id
     * @return
     */
    public T queryById(long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        return queryOne(criteria);
    }

    /**
     * 根据mallid查询数据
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


    public <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,Sort sort,
                                                Class<ResponseT> clazz) {
        return getPage(page.getPageIndex(), page.getPageSize(), criteria,sort, clazz);
    }
    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,Sort sort,
                                                Class<ResponseT> clazz) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        query.with(sort);
        var list = mongoTemplate.find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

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

    /**
     * 根据条件查询列表数据
     *
     * @param query
     * @return
     */
    public List<T> query(Query query) {
        return mongoTemplate.find(query, getClassT());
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

    /**
     * 根据条件查询数据并转换成指定类型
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


    /**
     * 根据条件查询单条数据
     * @param criteria
     * @return
     */
    public T queryOne(Criteria criteria) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, getClassT());
    }

    /**
     * 根据条件查询条数
     * @param criteria
     * @return
     */
    public long count(Criteria criteria) {
        criteria=setIsdel(criteria);
        Query query = new Query(criteria);
        return mongoTemplate.count(query, getClassT());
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

    private void clearEntityChangeMap(T t) {
        var idval = t.getChangeMap().get("id");
        t.getChangeMap().clear();
        t.getChangeMap().put("id", idval);
    }

//    public T saveXADYCMemberDiscount(T t) {
//        try {
//            t.setUpdateTime(LocalDateTime.now());
//            if (t.getId() > 0) {
//                if (updateById(t)) {
//                    return t;
//                }
//                return null;
//            } else {
//                t.setCreateTime(LocalDateTime.now());
//                t.setIsDel(false);
//                return mongoTemplate.insert(t);
//            }
//
//        } finally {
//            clearEntityChangeMap(t);
//        }
//
//    }
    // endregion
}
