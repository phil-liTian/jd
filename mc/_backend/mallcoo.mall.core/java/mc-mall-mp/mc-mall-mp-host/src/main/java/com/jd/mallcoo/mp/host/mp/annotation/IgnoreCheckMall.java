package com.jd.mallcoo.mp.host.mp.annotation;

import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;

/**
 * 忽略商场检查注解
 * 对应.NET: Mc.Mall.MP.WebSite.Filters.IgnoreCheckMallAttribute
 */
@Target({ElementType.METHOD, ElementType.TYPE})
@Retention(RetentionPolicy.RUNTIME)
public @interface IgnoreCheckMall {
}
