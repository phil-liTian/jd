package com.jd.mallcoo.custom.mpcore.repository.mongo;

import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.mp.contract.base.PageModel;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.IBaseEntity;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;

import java.util.List;
import java.util.function.ToDoubleFunction;

public interface IRepository <T extends IBaseEntity> {
    T queryById(T t);
    T queryById(long id);
    T queryByIdAndMallId(long id,long mallId);
    T queryById(long id, boolean primaryPreferred);
    <T2 extends BaseMallIdEntity> T2 queryByMallId(T2 t);
    T queryOneByMallId(long mallid);
    List<T> queryByMallId(long mallid);
    <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria, Class<ResponseT> clazz, ISortFunction sort, AdviceConvert<T,ResponseT> fun);
    <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Query query, Class<ResponseT> clazz, AdviceConvert<T,ResponseT> fun);
    <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T,ResponseT> fun);
    <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria, Class<ResponseT> clazz, String sortPropertyName, AdviceConvert<T,ResponseT> fun);
    <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,Class<ResponseT> clazz);
    <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,Class<ResponseT> clazz, String sortPropertyName);
    <ResponseT> Pager<ResponseT> getPage(PageModel page, Criteria criteria,Class<ResponseT> clazz, ISortFunction sort);
    List<T> query(Criteria criteria);
    List<T> query(Criteria criteria,ISortFunction sort);
    List<T> query();
    List<T> query(Query query);
    List<T> query(Query query,ISortFunction sort);
    List<T> query(Query query,ISortFunction sort, boolean primaryPreferred);
    <T2> List<T2> query(Criteria criteria, Class<T2> clazz);
    <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T,T2> fun);
    <T2> List<T2> query(Criteria criteria, Class<T2> clazz, AdviceConvert<T,T2> fun,ISortFunction sort);
    T queryOne(Criteria criteria);
    T queryOne(Criteria criteria, boolean primaryPreferred);
    Boolean exist(Criteria criteria);
    long count(Criteria criteria);
    Double sum(Criteria criteria, String sumField, ToDoubleFunction<? super T> mapper, String... groupField);
    List<T> queryById(long mallid, List<Long> ids);
    Boolean delById(T t);
    Boolean delById(Long id);
    Boolean updateById(T t);
    T saveEntity(T t);
    Boolean updateBath(Criteria criteria, T t);
    Boolean changeKey(Criteria criteria);
    void batchSaveEntity(List<T> ts);
    // 自定义更新
    void update(Query query, Update update);
    // 原子性更改
    T findOneAndUpdate(Criteria criteria,Update update,boolean isInsert);
}
