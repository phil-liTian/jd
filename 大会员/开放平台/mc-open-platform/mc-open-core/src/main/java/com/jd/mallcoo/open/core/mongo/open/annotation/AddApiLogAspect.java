package com.jd.mallcoo.open.core.mongo.open.annotation;

import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;

/**
 * 记录开放平台日志
 * 用于标记需要记录API日志的方法或类
 *
 * @author zhangzhiheng19
 */
@Target({ElementType.METHOD, ElementType.TYPE})
@Retention(RetentionPolicy.RUNTIME)
public @interface AddApiLogAspect {

}
