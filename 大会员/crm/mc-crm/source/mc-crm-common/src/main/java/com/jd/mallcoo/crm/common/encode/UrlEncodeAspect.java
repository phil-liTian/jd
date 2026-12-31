package com.jd.mallcoo.crm.common.encode;

import cn.hutool.core.util.URLUtil;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Pointcut;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.nio.charset.Charset;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 对标注了UTF8Encode注解的String字段进行UrlEncode转码
 *
 * @author yuanchengman
 * @date 2021-08-06
 */
@Aspect
@Component
public class UrlEncodeAspect {
    @Pointcut("@annotation(com.jd.mallcoo.crm.common.encode.UrlEncode)")
    public void pointcut() {
    }

    @Around(value = "pointcut()")
    public Object around(ProceedingJoinPoint joinPoint) throws Throwable {
        Object object = joinPoint.proceed();
        changeValue(object, null);
        return object;
    }

    private void changeValue(Object obj, Class<?> clazz) throws Exception {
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
                    changObjectValue(_obj, clazz);
                }
            }
        } else {
            changObjectValue(obj, clazz);
        }
    }

    private void changObjectValue(Object obj, Class<?> clazz) throws Exception {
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
            UrlEncode urlEncode = field.getAnnotation(UrlEncode.class);
            if (urlEncode != null) {
                //成员变量为private,故必须进行此操
                field.setAccessible(true);
                Object fieldValue = field.get(obj);
                if (fieldValue instanceof String) {
                    String afterValue = URLUtil.encodeAll((String) fieldValue, Charset.forName(urlEncode.value()));
                    field.set(obj, afterValue);
                }
            } else {
                // 当类中字段为自定义类型时
                //成员变量为private,故必须进行此操
                field.setAccessible(true);
                Object fieldValue = field.get(obj);
                if (!isBasicType(fieldValue)) {
                    changeValue(fieldValue, clazz);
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
}
