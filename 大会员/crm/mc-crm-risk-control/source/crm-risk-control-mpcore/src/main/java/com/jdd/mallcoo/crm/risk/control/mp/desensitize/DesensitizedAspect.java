package com.jdd.mallcoo.crm.risk.control.mp.desensitize;

import com.jdd.mallcoo.risk.control.common.annotations.Desensitized;
import org.aspectj.lang.JoinPoint;
import org.aspectj.lang.annotation.AfterReturning;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Pointcut;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.util.List;
import java.util.Map;
import java.util.Objects;

/**
 * @author yuanchengman
 * @date 2021-01-29
 */
@Aspect
@Component
public class DesensitizedAspect {

    // 在有Desensitized注解的方法上切入
    @Pointcut("@annotation(com.jdd.mallcoo.risk.control.common.annotations.Desensitized)")
    private void pointcut() {
    }

    @AfterReturning(value = "pointcut()", returning = "returnValue")
    public void after(JoinPoint joinPoint, Object returnValue) {
        try {
            changeValue(returnValue, null);
        } catch (Exception e) {

        }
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
        Class<?> resultClz = clazz == null ? obj.getClass() : clazz;
        // 获取class里的所有字段  父类字段获取不到
        Field[] fieldInfo = resultClz.getDeclaredFields();
        for (Field field : fieldInfo) {
            Desensitized desensitized = field.getAnnotation(Desensitized.class);
            if (desensitized != null) {
                if (!DesensitizeCheckUtils.isDesensitized(desensitized.value())) {
                    continue;
                }

                //成员变量为private,故必须进行此操
                field.setAccessible(true);
                Object fieldValue = field.get(obj);
                String afterValue = getAfterValue(desensitized, fieldValue);
                if (Objects.nonNull(afterValue)) {
                    field.set(obj, afterValue);
                }
            }
            if (field.getType().equals(Object.class) || field.getType().equals(List.class)) {
                //成员变量为private,故必须进行此操
                field.setAccessible(true);
                Object fieldValue = field.get(obj);
                changeValue(fieldValue, clazz);
            }
        }

        Class<?> superclass = resultClz.getSuperclass();
        if (superclass != null) {
            changeValue(obj, superclass);
        }
    }

    private String getAfterValue(Desensitized desensitized, Object originValue) {
        return DesensitizedUtils.desensivize(desensitized.value(), (String) originValue);
    }
}
