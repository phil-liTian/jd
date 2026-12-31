package com.jd.mallcoo.invoicecenter.common.utils;

import cn.hutool.core.util.ReflectUtil;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;

import java.lang.reflect.Field;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:17
 * @desc : 文件描述
 */
public class ObjectUtil {
    public static Object getFieldValue(Field field, Object obj) {
        try {
            Method readMethod = getReadMethod(field, obj);
            if (readMethod == null) {
                return null;
            }

            Object value = readMethod.invoke(obj);

            if(value == null && field.getType().equals(String.class)) {
                return "";
            }else{
                return value;
            }
        } catch (IllegalAccessException | InvocationTargetException e) {
            throw new BizException(500, "JSON序列化异常：" + e.getMessage());
        }
    }

    private static Method getReadMethod(Field field, Object obj) {
        String name = field.getName();
        String getterName = parGetName(name);
        return ReflectUtil.getMethodByName(obj.getClass(), getterName);
    }

    /**
     * 拼接某属性的 get方法
     */
    private static String parGetName(String fieldName) {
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
