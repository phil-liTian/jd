package com.jd.mallcoo.track.rest.handlermethodargumentresolver;

import java.lang.annotation.*;

/**
 * @author gonghaimin
 */
@Target(ElementType.PARAMETER)
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface RequestParamRectifier {
    boolean required() default true;

    String defaultValue() default "";
}
