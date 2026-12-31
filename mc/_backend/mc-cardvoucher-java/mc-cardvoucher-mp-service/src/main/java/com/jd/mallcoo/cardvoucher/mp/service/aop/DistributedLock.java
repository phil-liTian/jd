package com.jd.mallcoo.cardvoucher.mp.service.aop;

import java.lang.annotation.Documented;
import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;

/**
 * Redis 分布式锁注解，基于 Redisson RLock。
 * <p>
 * 使用 SpEL 表达式指定锁 key，支持 {@code #dto.ruleNo} 等参数引用。
 * 锁策略：非阻塞获取（waitTime=0），10 秒自动释放。
 */
@Target(ElementType.METHOD)
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface DistributedLock {

    /** 锁 key 的 SpEL 表达式，如 {@code #dto.ruleNo} */
    String key();

    /** 锁前缀，默认 "Rule_Modify_" */
    String prefix() default "Rule_Modify_";

    /** 锁过期时间（秒），默认 10 */
    long leaseTime() default 10;

    /** 获取锁失败时的提示信息 */
    String failMessage() default "操作频繁，请稍后重试";
}