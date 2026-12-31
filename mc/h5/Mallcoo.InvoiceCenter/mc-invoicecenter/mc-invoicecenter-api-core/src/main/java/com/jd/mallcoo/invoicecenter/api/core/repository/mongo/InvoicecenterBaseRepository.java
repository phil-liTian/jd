package com.jd.mallcoo.invoicecenter.api.core.repository.mongo;

import cn.hutool.core.util.ReflectUtil;
import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.common.config.MyEnumToIntegerConverterFactory;
import com.jd.mallcoo.invoicecenter.common.config.MyIntegerToEnumConverterFactory;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;
import com.jd.mallcoo.invoicecenter.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invoicecenter.common.utils.ObjectUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.annotation.Transient;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.core.convert.MongoCustomConversions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.lang.reflect.Field;
import java.lang.reflect.ParameterizedType;
import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
public class InvoicecenterBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("invoicecenterMongoProperties") MongoProperties mongoProperties,
                         @Qualifier("invoicecenterMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
        MappingMongoConverter mongodbMapping = (MappingMongoConverter) mongoTemplate.getConverter();
        mongodbMapping.setCustomConversions(customConversions()); // tell mongodb to use the custom converters
        mongodbMapping.afterPropertiesSet();
    }

    private Class classT;

    protected Class getClassT() {
        if (classT == null) {
            classT = (Class) ((ParameterizedType) getClass().getGenericSuperclass())
                    .getActualTypeArguments()[0];
        }
        return classT;
    }

    public MongoCustomConversions customConversions() {
        return new MongoCustomConversions(Arrays.asList(new MyIntegerToEnumConverterFactory(),new MyEnumToIntegerConverterFactory()));
    }

    /**
     *分页获取数据
     * @param query
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public <ResponseT> Pager<ResponseT> getPage(Query query, int pageIndex, int pageSize, Class<ResponseT> clazz) {
        var count = count(query);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        var list = getList(query);
        return new Pager<>(pageIndex, pageSize, count, ModelConverterUtil.toVos(list, clazz));
    }

    /**
     *分页获取数据
     * @param query
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public  Tuple2<Long,List<TEntity>> getPageData(Query query, int pageIndex, int pageSize) {
        var count = count(query);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        var list = getList(query);
        return Tuples.of(count,list);
    }

    /**
     * 批量获取数据
     * @param criteria
     * @param clazz
     * @param <ResponseT>
     * @return
     */
    public <ResponseT> List<ResponseT> getList(Criteria criteria, Class<ResponseT> clazz) {
        var list = getList(new Query(criteria));
        return ModelConverterUtil.toVos(list, clazz);
    }

    public <ResponseT> List<ResponseT> getList(Query query, Class<ResponseT> clazz) {
        var list = getList(query);
        return ModelConverterUtil.toVos(list, clazz);
    }

    public  List<TEntity> getList(Criteria criteria) {
        return getList(new Query(criteria));
    }

    public  TEntity get(Criteria criteria) {
        return get(new Query(criteria));
    }

    public TEntity getEntityByMallIdAndId(long mid,Object id) {
        var criteria = Criteria.where(DBConst.MAll_ID).is(mid)
                .and(DBConst.ID).is(id)
                .and(DBConst.IS_DEL).ne(true);
        return get(new Query(criteria));
    }

    /**
     * 更新
     * @param entity
     * @return
     */
    public TEntity findOneAndUpdate(TEntity entity,String... fieldNames){
        try {
            var map=getMapByObject(entity,"id",fieldNames);
            return findOneAndUpdate(map.getT1(),map.getT2());
        }catch (Exception ex)
        {
            throw new BizException(0,ex.getMessage());
        }
    }

    /**
     * 获取更新数据map
     * @param entity
     * @param accordingFieldName
     * @param fieldNames
     * @return
     */
    protected Tuple2<Map<String,Object>,Map<String,Object>> getMapByObject(Object entity, String accordingFieldName, String... fieldNames){
        Map<String, Object> updateMap = new HashMap<>();
        Map<String,Object> according=new HashMap<>();
        try {
            Field[] fields = ReflectUtil.getFields(entity.getClass());
            for (Field field : fields) {
                var annotation= field.getAnnotation(org.springframework.data.mongodb.core.mapping.Field.class);
                var fieldName = field.getName();
                var annotationFieldName="";
                if(annotation!=null){
                    annotationFieldName=annotation.value();
                }
                if(fieldName.equals("id")&& StringUtils.isEmpty(annotationFieldName)){
                    annotationFieldName= DBConst.ID;
                }
                var finalAnnotationFieldName=annotationFieldName;
                if(Arrays.stream(fieldNames).filter(key->key.equals(fieldName)||key.equals(finalAnnotationFieldName)).findAny().isPresent()){
                    updateMap.put(StringUtils.isEmpty(annotationFieldName)?fieldName:annotationFieldName, ObjectUtil.getFieldValue(field,entity));
                }
                if(accordingFieldName.equals(fieldName)||accordingFieldName.equals(finalAnnotationFieldName)){
                    according.put(StringUtils.isEmpty(annotationFieldName)?fieldName:annotationFieldName, ObjectUtil.getFieldValue(field,entity));
                }
            }
        }catch (Exception ex){
            throw new BizException(0,ex.getMessage());
        }
        return Tuples.of(according,updateMap);
    }

    /**
     * 获取更新数据map
     * @param entity
     * @return
     */
    protected Update getUpdateByObject(Object entity,boolean isUpsert){
        Update update = new Update();
        try {
            Field[] fields = ReflectUtil.getFields(entity.getClass());
            for (Field field : fields) {
                // 忽略字段
                var transientField = field.getAnnotation(Transient.class);
                if(transientField != null)
                    continue;

                var annotation= field.getAnnotation(org.springframework.data.mongodb.core.mapping.Field.class);
                var fieldName = field.getName();
                var annotationFieldName="";
                if(annotation!=null){
                    annotationFieldName=annotation.value();
                }

                if(fieldName.equals("id")&& StringUtils.isEmpty(annotationFieldName)){
                    annotationFieldName= DBConst.ID;
                }
                fieldName = StringUtils.isEmpty(annotationFieldName)?fieldName:annotationFieldName;
                var idField = field.getAnnotation(AutoIncKey.class);
                var fafa = field.getType()+field.getName();
                if(idField != null){
                    if(isUpsert && field.getType().equals(Long.TYPE))
                        update.setOnInsert(fieldName,createIncID());
                }
                else{
                    update.set(fieldName, ObjectUtil.getFieldValue(field,entity));
                }
            }
        }catch (Exception ex){
            throw new BizException(0,ex.getMessage());
        }
        return update;
    }

    public Boolean updateFieldsById(Long id, Map<String, Object> fields) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Update update = new Update();
        fields.forEach((key, val) -> {
            if (!key.equals("id")) {
                update.set(key, val);
            }
        });
        if(!fields.containsKey("LastUpdateTime")){
            update.set("LastUpdateTime", LocalDateTime.now());
        }
        mongoTemplate.updateFirst(new Query(criteria),update, getClassT());
        return true;
    }

    public TEntity getPrimary(Tkey id) {
        Query query = Query.query(Criteria.where(this.getIdKey()).is(id));
        this.mongoTemplate.setReadPreference(ReadPreference.primary());
        try {
            return this.mongoTemplate.findOne(query, this.getEntityClass());
        }
        finally {
            this.mongoTemplate.setReadPreference(ReadPreference.secondary());
        }
    }

    public TEntity getPrimary(Criteria criteria) {
        Query query = new Query(criteria);
        this.mongoTemplate.setReadPreference(ReadPreference.primary());
        try {
            return this.mongoTemplate.findOne(query, this.getEntityClass());
        }
        finally {
            this.mongoTemplate.setReadPreference(ReadPreference.secondary());
        }
    }
}
