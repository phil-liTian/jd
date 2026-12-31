package com.jd.mallcoo.crm.mp.aspect;

import java.lang.annotation.*;

/**
 * 自动填充字段的注解，作用于方法上，只对方法的第一个参数起效，且第一个参数必须是对象类型。
 *
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
@Target(ElementType.METHOD)
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface AutoFill {
    AutoFillTypeEnum autoFillType() default AutoFillTypeEnum.INSERT;
}
