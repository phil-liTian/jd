package com.jd.mallcoo.custom.common.annotations;


import com.jd.mallcoo.custom.common.enums.CommonEnum;

import java.lang.annotation.Documented;
import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;

/**
 * @author liuxiaoqing45
 * @date 2021-12-07
 */
@Target({ElementType.FIELD})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface ExcelAttribute {
    /**
     * 排序
     * @return
     */
     int order() default 0;

    /**
     * 表头名称
     * @return
     */
     String headerName() default "";

    /**
     * 格式化
     * @return
     */
     String dateTimeFormatString() default "";

    /**
     * 枚举值类型
     * 1： 枚举code  2：枚举desc
     * @return
     */
     int enumValueType() default 0;

    /**
     * 枚举值class
     * @return
     */
      Class<? extends CommonEnum>  enumClazz() default CommonEnum.class;

    /**
     * 默认值
     * @return
     */
     String defaultValue() default "";
}
