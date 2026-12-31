package com.jd.mallcoo.open.core.mongo.open.interceptor;

import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.reflect.MethodSignature;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

/**
 * HttpTransportService切面
 */
@Aspect
@Component
public class HttpTransportInterceptor {

    private static final Logger logger = LoggerFactory.getLogger(HttpTransportInterceptor.class);

    /**
     * 统计 BaseHttpTransportService 类中方法执行耗时
     */
    @Around("execution (* com.jd.mallcoo.open.core.mongo.open.service.BaseHttpTransportService.*(..))")
    public Object executeAround(ProceedingJoinPoint joinPoint) throws Throwable {

        // 定义返回对象、得到方法需要的参数
        Object obj = null;
        Object[] args = joinPoint.getArgs();
        long startTime = System.currentTimeMillis();

        // 执行方法
        obj = joinPoint.proceed(args);

        long endTime = System.currentTimeMillis();

        // 获取执行的方法名
        MethodSignature signature = (MethodSignature) joinPoint.getSignature();
        String methodName = signature.getName();
        // 调用的外围 url
        Object url = args[0];

        // 打印耗时的信息
        long diffTime = endTime - startTime;
        logger.warn(methodName + " " + url + " 方法执行耗时：" + diffTime + " ms");

        return obj;
    }

}
