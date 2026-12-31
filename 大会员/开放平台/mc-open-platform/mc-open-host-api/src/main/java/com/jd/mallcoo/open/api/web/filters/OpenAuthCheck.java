package com.jd.mallcoo.open.api.web.filters;

import java.lang.annotation.*;

/**
 * @author fanweihua3
 */
@Retention(RetentionPolicy.RUNTIME)
@Target({ElementType.METHOD, ElementType.TYPE})
@Documented
public @interface OpenAuthCheck {

    String clientName() default "";


}
