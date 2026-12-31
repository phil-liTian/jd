package com.jd.mallcoo.crm.common.converter;

import cn.hutool.core.collection.CollUtil;
import org.apache.ibatis.type.TypeException;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Pointcut;
import org.springframework.stereotype.Component;

import java.lang.reflect.Constructor;
import java.lang.reflect.Field;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 枚举值转换切片实现，对有EnableEnumValueConvert注解的方法做切片处理。
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
@Aspect
@Component
public class EnumValueConvertAspect {
    @Pointcut("@annotation(com.jd.mallcoo.crm.common.converter.EnableEnumValueConvert)")
    public void pointcut() {
    }

    @Around(value = "pointcut() && @annotation(convert)")
    public Object around(ProceedingJoinPoint joinPoint, EnableEnumValueConvert convert) throws Throwable {
        Object object = joinPoint.proceed();
        changeValue(object, null, convert);
        return object;
    }

    private void changeValue(Object obj, Class<?> clazz, EnableEnumValueConvert convert) throws Exception {
        //基本类型不作操作
        if (obj instanceof Map) {
            //changeMapValue(obj);
        } else if (obj instanceof List) {
            @SuppressWarnings("unchecked")
            List<Object> list = (List<Object>) obj;
            for (Object _obj : list) {
                if (_obj instanceof Map) {
                    //changeMapValue(_obj);
                } else {
                    convertEnumValue(_obj, clazz, convert);
                }
            }
        } else {
            convertEnumValue(obj, clazz, convert);
        }
    }

    private void convertEnumValue(Object obj, Class<?> clazz, EnableEnumValueConvert convert) throws Exception {
        if (obj == null) {
            return;
        }

        if (isBasicType(obj)) {
            return;
        }

        Class<?> resultClz = clazz == null ? obj.getClass() : clazz;
        // 获取class里的所有字段  父类字段获取不到
        Field[] fieldInfo = resultClz.getDeclaredFields();
        for (Field field : fieldInfo) {
            EnumValueConvert enumValueConvert = field.getAnnotation(EnumValueConvert.class);
            if (enumValueConvert != null) {
                //成员变量为private,故必须进行此操
                field.setAccessible(true);
                Object fieldValue = field.get(obj);
                EnumValueConverter instance = getInstance(enumValueConvert.value());
                if (field.getType().getTypeName().equals(Integer.class.getTypeName())) {
                    Integer newValue = getNewValue((Integer) fieldValue, instance, convert);
                    field.set(obj, newValue);
                } else if (field.getType().getTypeName().equals(List.class.getTypeName())) {
                    List<Integer> list = (List<Integer>) fieldValue;
                    if (CollUtil.isEmpty(list)) {
                        continue;
                    }
                    List<Integer> newList = new ArrayList<>();
                    for (Integer integer : list) {
                        newList.add(getNewValue(integer, instance, convert));
                    }
                    field.set(obj, newList);
                }
            } else {
                // 当类中字段为自定义类型时
                //成员变量为private,故必须进行此操
                field.setAccessible(true);
                Object fieldValue = field.get(obj);
                if (!isBasicType(fieldValue)) {
                    changeValue(fieldValue, clazz, convert);
                }
            }
        }
    }

    private boolean isBasicType(Object obj) {
        if (obj == null) {
            return false;
        }

        return !(obj.getClass().getName().startsWith("com.jd.mallcoo") || obj instanceof ArrayList);
    }

    private EnumValueConverter getInstance(Class<? extends EnumValueConverter> converterClass) {
        try {
            Constructor<? extends EnumValueConverter> constructor = converterClass.getConstructor();
            return constructor.newInstance();
        } catch (Exception e) {
            throw new TypeException("Unable to find a usable constructor for " + converterClass, e);
        }
    }

    private Integer getNewValue(Integer originValue, EnumValueConverter converter, EnableEnumValueConvert convert) {
        if (ConvertDirectionEnum.USER_CENTER.equals(convert.value())) {
            return converter.toUserEnumValue(originValue);
        }
        return converter.toCrmEnumValue(originValue);
    }
}
