package com.jd.mallcoo.mp.user.auth.filters;


import java.lang.annotation.*;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/23 15:55
 */
@Retention(RetentionPolicy.RUNTIME)
@Target({ElementType.METHOD, ElementType.TYPE})
@Documented
public @interface IgnoreCheckStatus {
}
