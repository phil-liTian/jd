package com.jd.mallcoo.sms.center.common.annotation;

import java.lang.annotation.*;

/**
 * @author lxq
 * @date 2023-05-17
 */

@Target({ElementType.FIELD, ElementType.TYPE})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface JsonEnum {
    String value() default "";
}
