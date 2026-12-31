package com.jd.mallcoo.crm.common.encode;

import java.lang.annotation.*;

/**
 * 对字符串字段进行 UrlEncode 转码
 *
 * @author yuanchengman
 * @date 2021-08-06
 */
@Target({ElementType.METHOD, ElementType.FIELD})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface UrlEncode {
    String value() default "UTF-8";
}
