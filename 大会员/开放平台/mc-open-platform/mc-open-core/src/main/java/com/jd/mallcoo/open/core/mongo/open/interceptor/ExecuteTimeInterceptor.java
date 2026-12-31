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
 * 方法执行时间统计
 */
@Aspect
@Component
@Order(1) // 定义优先级，num越小，优先级越高
public class ExecuteTimeInterceptor {

    private static final Logger logger = LoggerFactory.getLogger(ExecuteTimeInterceptor.class);

    /**
     * 统计@ExecuteTimeAspect注解标记的方法执行耗时
     */
    @Around("@annotation(com.jd.mallcoo.open.core.mongo.open.annotation.ExecuteTimeAspect)")
    public Object executeTimeAround(ProceedingJoinPoint joinPoint) throws Throwable {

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

        // 打印耗时的信息
        long diffTime = endTime - startTime;
        logger.warn(methodName + " 方法执行耗时：" + diffTime + " ms");

        return obj;
    }

}
