package com.jd.mallcoo.sms.center.mp.core.repository.mongo;

import cn.hutool.core.util.ReflectUtil;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.common.config.MyEnumToIntegerConverterFactory;
import com.jd.mallcoo.sms.center.common.config.MyIntegerToEnumConverterFactory;
import com.jd.mallcoo.sms.center.common.exception.BizException;
import com.jd.mallcoo.sms.center.common.utils.ModelConverterUtil;
import com.jd.mallcoo.sms.center.common.utils.ObjectUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.core.convert.MongoCustomConversions;
import org.springframework.data.mongodb.core.query.Query;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

/**
 * @author lxq
 * @date 2023-04-25
 */
public class SMSCenterBaseRepo<TEntity, TKey> extends MongoRepository<TEntity, TKey> {
    @Autowired
    public void initRepo(@Qualifier("mallCooHttpMongodbProperties") MongoProperties mongoProperties, @Qualifier("mallCooHttpMongodbSequence") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
        MappingMongoConverter mongodbMapping = (MappingMongoConverter) mongoTemplate.getConverter();
        mongodbMapping.setCustomConversions(customConversions()); // tell mongodb to use the custom converters
        mongodbMapping.afterPropertiesSet();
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
    public <ResponseT> Pager<ResponseT> getPage(Query query,int pageIndex,int pageSize,Class<ResponseT> clazz) {
        var count = count(query);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        var list = getList(query);
        return new Pager<>(pageIndex, pageSize, count, ModelConverterUtil.toVos(list, clazz));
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
                if(fieldName.equals("id")&&StringUtils.isEmpty(annotationFieldName)){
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

}
