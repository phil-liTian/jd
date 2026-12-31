package com.jd.paas.custom.mp.contract.annotation;

import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;

/**
 * 用于标识字段需要掩码的类型以及掩码的位数
 * 用法：在easyexcel导出实体类中，对导出时需进行掩码的字段进行标识，同时在 @ExcelProperty 注解中指定转换类 converter = MaskConverter.class
 * 例如：
 *     @Mask(type = Mask.MaskType.BOTH_ENDS, mode = Mask.MaskMode.PRESERVE, length = 1)
 *     @ExcelProperty(value = "用户ID", converter = MaskConverter.class)
 *     private Long uid;
 */
@Retention(RetentionPolicy.RUNTIME)
@Target(ElementType.FIELD)
public @interface Mask {

    /**
     * 掩码类型
     */
    MaskType type() default MaskType.MIDDLE;

    /**
     * 掩码位数
     */
    int length() default 4;

    /**
     * 掩码方式
     */
    MaskMode mode() default MaskMode.MASK;

    /**
     * 掩码类型枚举
     */
    enum MaskType {
        /**
         * 首部掩码
         */
        START,
        /**
         * 尾部掩码
         */
        END,
        /**
         * 中间掩码
         */
        MIDDLE,
        /**
         * 两边掩码
         */
        BOTH_ENDS
    }

    /**
     * 掩码方式枚举
     */
    enum MaskMode {
        /**
         * 对指定位数进行掩码
         */
        MASK,
        /**
         * 保留指定位数，其余掩码
         */
        PRESERVE
    }
}
