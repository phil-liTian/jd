package com.jd.mallcoo.common.core.config;

import cn.hutool.core.util.ObjectUtil;
import org.apache.ibatis.executor.resultset.ResultSetHandler;
import org.apache.ibatis.plugin.*;
import org.apache.ibatis.reflection.MetaObject;
import org.apache.ibatis.reflection.SystemMetaObject;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.sql.Statement;
import java.util.ArrayList;
import java.util.List;

/**
 * mybatis查询结果拦截器，若手机号(字段名：mobile)以 ‘phone’(不区分大小写)开头，则替换成空字符串。
 *
 * @author yuanchengman
 * @date 2022-12-15
 */
@Intercepts({
        @Signature(type = ResultSetHandler.class, method = "handleResultSets", args = {Statement.class})
})
public class MobileInterceptor implements Interceptor {

    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Override
    public Object intercept(Invocation invocation) throws Throwable {
        // 获取到返回结果
        Object returnValue = invocation.proceed();

        // 对结果进行处理
        try {
            if (returnValue instanceof ArrayList<?>) {
                List<?> list = (ArrayList<?>) returnValue;
                for (int index = 0; index < list.size(); index++) {
                    Object returnItem = list.get(index);
                    if (ObjectUtil.isBasicType(returnItem)) {
                        continue;
                    }

                    String fieldName = "mobile";
                    MetaObject metaReturnItem = SystemMetaObject.forObject(returnItem);
                    if (metaReturnItem.hasGetter(fieldName)) {
                        Object fieldValue = metaReturnItem.getValue(fieldName);
                        if (fieldValue instanceof String) {
                            String fieldValueStr = (String) fieldValue;
                            if (fieldValueStr != null && fieldValueStr.toLowerCase().startsWith("phone")) {
                                metaReturnItem.setValue(fieldName, "");
                            }
                        }
                    }
                }
            }
        } catch (Exception e) {
            logger.error("MobileInterceptorEx", e);
        }

        return returnValue;
    }


    /**
     * 主要是为了把这个拦截器生成一个代理放到拦截器链中
     * 包装目标对象 为目标对象创建代理对象
     *
     * @param target
     * @return
     */
    public Object plugin(Object target) {
        return Plugin.wrap(target, this);
    }
}
