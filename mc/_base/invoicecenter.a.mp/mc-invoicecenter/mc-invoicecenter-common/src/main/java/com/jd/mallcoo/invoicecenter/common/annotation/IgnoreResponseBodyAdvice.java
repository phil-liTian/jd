package com.jd.mallcoo.invoicecenter.common.annotation;

import java.lang.annotation.*;

/**
 * 忽略接口返回增强
 *
 * @author mallcoo
 */
@Target({ElementType.METHOD})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface IgnoreResponseBodyAdvice {
}
