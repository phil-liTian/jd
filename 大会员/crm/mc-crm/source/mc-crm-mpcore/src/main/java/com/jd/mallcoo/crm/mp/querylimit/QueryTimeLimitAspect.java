package com.jd.mallcoo.crm.mp.querylimit;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import org.apache.commons.lang3.ArrayUtils;
import org.aspectj.lang.JoinPoint;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Before;
import org.aspectj.lang.annotation.Pointcut;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;
import java.util.Objects;

/**
 * @author yuanchengman
 * @date 2021-01-27
 */
@Aspect
@Component
public class QueryTimeLimitAspect {

    private static final Logger LOGGER = LoggerFactory.getLogger(QueryTimeLimitAspect.class);

    private ThreadLocal<DesensitizeSetting> desensitizeSetting = new ThreadLocal<>();

    // 在有QueryTimeLimit注解的方法上切入
    @Pointcut("@annotation(com.jd.mallcoo.crm.mp.querylimit.QueryTimeLimit)")
    private void pointcut() {
    }

    @Before("pointcut() && @annotation(queryTimeLimit)")
    public void before(JoinPoint joinPoint, QueryTimeLimit queryTimeLimit) {
        // 获取目标对象方法参数
        Object[] args = joinPoint.getArgs();

        try {
            initDesensitizeSetting(args);

            if (!QueryLimitCheckUtils.isQueryLimit(desensitizeSetting.get(), queryTimeLimit.type())) {
                return;
            }

            String[] fieldNames = queryTimeLimit.fieldNames();
            if (ArrayUtils.isEmpty(fieldNames)) {
                return;
            }

            // 遍历参数 修改特定字段对象的值 （map list<domain> domain）
            for (Object obj : args) {
                try {
                    changeValue(queryTimeLimit, obj, fieldNames);
                } catch (Exception e) {
                    LOGGER.error(MessageFormat.format("QueryTimeLimitAspect 发生异常:{0}. args:{1}.", e.getMessage(), JSON.toJSONString(args)));
                }
            }
        } finally {
            desensitizeSetting.remove();
        }
    }

    private void initDesensitizeSetting(Object[] args) {
        for (Object arg : args) {
            if (arg instanceof DesensitizeSetting) {
                desensitizeSetting.set((DesensitizeSetting) arg);
            }
        }
    }

    private void changeValue(QueryTimeLimit limitTypeEnum, Object obj, String[] fieldNames) throws Exception {
        //基本类型不作操作
        if (obj instanceof Map) {
            changeMapValue(limitTypeEnum, obj, fieldNames);
        } else if (obj instanceof List) {
            @SuppressWarnings("unchecked")
            List<Object> list = (List<Object>) obj;
            for (Object _obj : list) {
                if (_obj instanceof Map) {
                    changeMapValue(limitTypeEnum, _obj, fieldNames);
                } else {
                    changObjectValue(limitTypeEnum, _obj, fieldNames);
                }
            }
        } else {
            changObjectValue(limitTypeEnum, obj, fieldNames);
        }
    }

    private void changeMapValue(QueryTimeLimit limitTypeEnum, Object obj, String[] fieldNames) throws Exception {
        Map<String, Object> map = (Map<String, Object>) obj;
        for (int i = 0; i < fieldNames.length; i++) {
            if (map.containsKey(fieldNames[i])) {
//                Object fieldValue = map.get(fieldNames[i]);
                Object afterValue = QueryLimitCheckUtils.getQueryTime(desensitizeSetting.get(), limitTypeEnum.category(), i);
                if (Objects.nonNull(afterValue)) {
                    map.put(fieldNames[i], afterValue);
                }
            }
        }
    }

    private void changObjectValue(QueryTimeLimit limitTypeEnum, Object obj, String[] fieldNames) throws Exception {
        Class<?> resultClz = obj.getClass();
        // 获取class里的所有字段  父类字段获取不到    注：如果出现加密解密失败 请先查看idno是否在父类中
        Field[] fieldInfo = resultClz.getDeclaredFields();
        for (Field field : fieldInfo) {
            for (int i = 0; i < fieldNames.length; i++) {
                if (fieldNames[i].equals(field.getName())) {
                    //成员变量为private,故必须进行此操
                    field.setAccessible(true);
                    LocalDateTime fieldValue = (LocalDateTime) field.get(obj);
                    LocalDateTime afterValue = QueryLimitCheckUtils.getQueryTime(desensitizeSetting.get(), limitTypeEnum.category(), i);
                    if (Objects.nonNull(afterValue)) {
                        if (fieldValue == null || i == 0 && fieldValue.isBefore(afterValue) || i == 1 && fieldValue.isAfter(afterValue)) {
                            field.set(obj, afterValue);
                        }
                    }
                    break;
                }
            }
        }
    }
}
