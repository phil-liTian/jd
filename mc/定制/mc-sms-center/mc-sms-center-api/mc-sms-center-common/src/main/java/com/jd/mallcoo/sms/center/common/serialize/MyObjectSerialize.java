package com.jd.mallcoo.sms.center.common.serialize;

import cn.hutool.core.convert.Convert;
import cn.hutool.core.util.ReflectUtil;
import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.core.JsonGenerator;
import com.fasterxml.jackson.databind.JsonSerializer;
import com.fasterxml.jackson.databind.SerializerProvider;
import com.jd.mallcoo.sms.center.common.annotation.JsonEnum;
import com.jd.mallcoo.sms.center.common.enums.CommonEnum;
import com.jd.mallcoo.sms.center.common.exception.BizException;

import java.io.IOException;
import java.lang.reflect.Field;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;

/**
 * @author lxq
 * @date 2023-05-18
 */
public class MyObjectSerialize<T> extends JsonSerializer<T> {
    @Override
    public void serialize(T obj, JsonGenerator generator, SerializerProvider serializers) throws IOException {
        generator.writeStartObject();
        writeObj(obj, generator);
        generator.writeEndObject();
    }

    private void writeObj(T obj, JsonGenerator generator) throws IOException {
        Field[] fields = ReflectUtil.getFields(obj.getClass());
        for (Field field : fields) {
            JsonIgnore annotation = field.getAnnotation(JsonIgnore.class);
            Method readMethod = getReadMethod(field, obj);
            if (annotation != null || readMethod == null) {
                continue;
            }
            String fieldName = getFieldName(field);
            Object fieldValue = getFieldValue(field, obj);
            JsonEnum jsonEnumAnnotation = field.getAnnotation(JsonEnum.class);
            if (jsonEnumAnnotation != null) {
                try {
                    writeEnumObj(field, fieldName, fieldValue, generator);
                }catch (Exception ex){
                    generator.writeFieldName(fieldName);
                    generator.writeObject(fieldValue);
                }
            } else {
                generator.writeFieldName(fieldName);
                generator.writeObject(fieldValue);
            }

        }
    }

    private void  writeEnumObj(Field field,String fieldName,Object fieldValue, JsonGenerator generator) throws IOException {
        JsonEnum jsonEnumAnnotation = field.getAnnotation(JsonEnum.class);
        if(jsonEnumAnnotation!=null){
            if(CommonEnum.class.isAssignableFrom(field.getType())){
                if(fieldValue==null){
                    generator.writeFieldName(fieldName);
                    generator.writeObject("");
                    generator.writeFieldName(fieldName+"_Desc");
                    generator.writeObject("");
                }else{
                    CommonEnum myEnum=(CommonEnum) fieldValue;
                    generator.writeFieldName(fieldName);
                    generator.writeObject(myEnum.getCode());
                    generator.writeFieldName(fieldName+"_Desc");
                    generator.writeObject(myEnum.getDesc());
                }
            }
        }
    }
    private String getFieldName(Field field) {
        String fieldName;
        JsonProperty jsonProperty = field.getAnnotation(JsonProperty.class);
        if (jsonProperty != null && StrUtil.isNotBlank(jsonProperty.value())) {
            fieldName = jsonProperty.value();
        } else {
            fieldName = field.getName();
        }
        return fieldName;
    }

    private Object getFieldValue(Field field, Object obj) {
        try {
            Method readMethod = getReadMethod(field, obj);
            if (readMethod == null) {
                return null;
            }

            Object value = readMethod.invoke(obj);
            Object defaultValue = defaultAnnotationValue(field);

            if (value == null && defaultValue != null) {
                return defaultValue;
            } else if(value == null && field.getType().equals(String.class)) {
                return "";
            }else{
                return value;
            }
        } catch (IllegalAccessException | InvocationTargetException e) {
            throw new BizException(500, "JSON序列化异常：" + e.getMessage());
        }
    }

    private Object defaultAnnotationValue(Field field) {
        JsonProperty annotation = field.getAnnotation(JsonProperty.class);
        if (annotation == null) {
            return null;
        }
        String s = annotation.defaultValue();
        return convertDefaultValueType(field, s);
    }

    private Object convertDefaultValueType(Field field, String value) {
        try {
            return Convert.convert(field.getType(), value);
        }catch (Exception ex){
            return null;
        }

    }

    private Method getReadMethod(Field field, Object obj) {
        String name = field.getName();
        String getterName = parGetName(name);
        return ReflectUtil.getMethodByName(obj.getClass(), getterName);
    }

    /**
     * 拼接某属性的 get方法
     */
    public static String parGetName(String fieldName) {
        if (StrUtil.isNotBlank(fieldName)) {
            int startIndex = 0;
            if (fieldName.charAt(0) == '_') {
                startIndex = 1;
            }
            return "get" + fieldName.substring(startIndex, startIndex + 1).toUpperCase() + fieldName.substring(startIndex + 1);
        }
        return null;
    }

}
