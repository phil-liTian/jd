package com.jd.mallcoo.mp.user.auth.filters;


import org.apache.commons.lang3.StringUtils;

import javax.validation.constraints.Null;
import java.lang.annotation.*;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/23 15:55
 */
@Retention(RetentionPolicy.RUNTIME)
@Target({ElementType.METHOD, ElementType.TYPE})
@Documented
public @interface CheckPermission {
    String[] value() default {};

    String siteId() default StringUtils.EMPTY;
}
