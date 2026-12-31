package com.jd.mallcoo.crm.common.converter;

import java.lang.annotation.*;

/**
 * 启用枚举值转换
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
@Target({ElementType.METHOD})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface EnableEnumValueConvert {
    ConvertDirectionEnum value();
}
