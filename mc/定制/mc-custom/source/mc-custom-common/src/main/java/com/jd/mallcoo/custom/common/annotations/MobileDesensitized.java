package com.jd.mallcoo.custom.common.annotations;

import java.lang.annotation.*;

/**
 * @author liuxiaoqing45
 * @date 2022-05-13
 */
@Target({ ElementType.METHOD ,ElementType.FIELD})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface MobileDesensitized {
    String[] value();
}
