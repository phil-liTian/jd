package com.jd.mallcoo.crm.common.converter;

import java.lang.annotation.*;

/**
 * crm与用户中心枚举转换注解
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
@Target({ElementType.FIELD})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface EnumValueConvert {
    Class<? extends EnumValueConverter> value() default CommonEnumValueConverter.class;
}
