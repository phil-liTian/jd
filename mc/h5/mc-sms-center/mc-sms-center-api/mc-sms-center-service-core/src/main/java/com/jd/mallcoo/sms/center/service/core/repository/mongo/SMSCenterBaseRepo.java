package com.jd.mallcoo.sms.center.service.core.repository.mongo;

import cn.hutool.core.util.ReflectUtil;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.common.config.MyEnumToIntegerConverterFactory;
import com.jd.mallcoo.sms.center.common.config.MyIntegerToEnumConverterFactory;
import com.jd.mallcoo.sms.center.common.exception.BizException;
import com.jd.mallcoo.sms.center.common.utils.ModelConverterUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.core.convert.MongoCustomConversions;
import org.springframework.data.mongodb.core.query.Query;

import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

/**
 * @author lxq
 * @date 2023-05-23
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
     *分/页获取数据
     *
     * ”？
     *
     *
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
     * 更新
     * @param entity
     * @return
     */
    public TEntity findOneAndUpdate(TEntity entity,String... fieldNames){
        try {
            Field IdField=entity.getClass().getField("id");
            Map<String,Object> according=Map.ofEntries(Map.entry(DBConst.ID,IdField.get(entity)));
            return findOneAndUpdate(according,getMapByObject(entity,fieldNames));
        }catch (Exception ex)
        {
            throw new BizException(0,ex.getMessage());
        }
    }

    /**
     * 根据object的字段名返回map,或者Field的value
     * @return
     */
    protected  Map<String,Object> getMapByObject(TEntity entity, String... fieldNames){
        Map<String, Object> result = new HashMap<>();
        try {
            Field[] fields = ReflectUtil.getFields(entity.getClass());
            for (Field field : fields) {
                var annotation= field.getAnnotation(org.springframework.data.mongodb.core.mapping.Field.class);
                var fieldName = field.getName();
                var annotationFieldName="";
                if(annotation!=null){
                    annotationFieldName=annotation.value();
                }
                var finalAnnotationFieldName=annotationFieldName;
                if(Arrays.stream(fieldNames).filter(key->key.equals(fieldName)||key.equals(finalAnnotationFieldName)).isParallel()){
                    result.put(StringUtils.isEmpty(annotationFieldName)?fieldName:annotationFieldName,field.get(entity));
                }
            }
        }catch (Exception ex){
            throw new BizException(0,ex.getMessage());
        }
        return  result;
    }
}