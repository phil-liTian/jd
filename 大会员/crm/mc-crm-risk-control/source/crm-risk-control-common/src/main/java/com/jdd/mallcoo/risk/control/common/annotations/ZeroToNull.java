package com.jdd.mallcoo.risk.control.common.annotations;

import java.lang.annotation.*;

/**
 * 标记的字段，若值为0，则会转换成null
 *
 * @author YUANCHENGMAN
 * @date 2020-10-16
 */
@Target({ElementType.FIELD, ElementType.TYPE})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface ZeroToNull {
}
