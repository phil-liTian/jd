package com.jd.mallcoo.crm.mp.desensitize;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import org.aspectj.lang.JoinPoint;
import org.aspectj.lang.annotation.AfterReturning;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Pointcut;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.util.ArrayList;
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

    private static Logger LOGGER = LoggerFactory.getLogger(DesensitizedAspect.class);

    private ThreadLocal<DesensitizeSetting> desensitizeInfo = new ThreadLocal<>();

    // 在有Desensitized注解的方法上切入
    @Pointcut("@annotation(com.jd.mallcoo.crm.common.annotations.Desensitized)")
    private void pointcut() {
    }

    @AfterReturning(value = "pointcut()", returning = "returnValue")
    public void after(JoinPoint joinPoint, Object returnValue) {
        try {
            initDesensitizeSetting(joinPoint);
            changeValue(returnValue, null);
        } catch (Exception e) {
            LOGGER.error("DesensitizedAspectError", e);
        } finally {
            desensitizeInfo.remove();
        }
    }

    private void initDesensitizeSetting(JoinPoint joinPoint) {
        // 返回被织入增强处理的目标对象       getThis：返回AOP框架为目标对象生成的代理对象
        Object target = joinPoint.getTarget();
        // 获取目标对象方法参数
        Object[] args = joinPoint.getArgs();

        for (Object arg : args) {
            if (arg instanceof DesensitizeSetting) {
                desensitizeInfo.set((DesensitizeSetting) arg);
            }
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
                    try {
                        changObjectValue(_obj, clazz);
                    } catch (Exception e) {
                        LOGGER.error("changeValue error", e);
                    }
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
            Desensitized desensitized = field.getAnnotation(Desensitized.class);
            if (desensitized != null) {
                if (!DesensitizeCheckUtils.isDesensitized(desensitizeInfo.get(), desensitized.value())) {
                    continue;
                }

                //成员变量为private,故必须进行此操
                field.setAccessible(true);
                Object fieldValue = field.get(obj);
                String afterValue = getAfterValue(desensitized, fieldValue);
                if (Objects.nonNull(afterValue)) {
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

        Class<?> superclass = resultClz.getSuperclass();
        if (superclass != null) {
            changeValue(obj, superclass);
        }
    }

    private String getAfterValue(Desensitized desensitized, Object originValue) {
        return DesensitizedUtils.desensivize(desensitized.value(), (String) originValue);
    }

    private boolean isBasicType(Object obj) {
        if (obj == null) {
            return false;
        }

        return !(obj.getClass().toString().contains("mallcoo") || obj instanceof ArrayList);
    }
}
