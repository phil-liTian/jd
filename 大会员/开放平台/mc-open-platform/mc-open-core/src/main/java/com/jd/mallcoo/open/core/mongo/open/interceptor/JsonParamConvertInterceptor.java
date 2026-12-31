package com.jd.mallcoo.open.core.mongo.open.interceptor;

import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.reflect.MethodSignature;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;

/**
 * 打印请求参数和返回参数转换前后的数据
 */
@Aspect
@Component
@Order(2) // 定义优先级，num越小，优先级越高
public class JsonParamConvertInterceptor {

    private static final Logger logger = LoggerFactory.getLogger(JsonParamConvertInterceptor.class);

    /**
     * 打印json转换日志
     */
    @Around("@annotation(com.jd.mallcoo.open.core.mongo.open.annotation.PrintJsonAspect)")
    public Object convertAround(ProceedingJoinPoint joinPoint) throws Throwable {

        // 定义返回对象、得到方法需要的参数
        Object obj = null;
        Object[] args = joinPoint.getArgs();

        // 执行方法
        obj = joinPoint.proceed(args);

        // 获取执行的方法名
        MethodSignature signature = (MethodSignature) joinPoint.getSignature();
        String methodName = signature.getName();

        logger.warn(methodName + " after convert : " + obj);

        return obj;
    }

}
