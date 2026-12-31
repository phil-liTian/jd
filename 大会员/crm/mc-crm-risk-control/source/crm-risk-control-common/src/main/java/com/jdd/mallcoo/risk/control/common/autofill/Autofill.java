package com.jdd.mallcoo.risk.control.common.autofill;

import java.lang.annotation.*;

/**
 * 自动填充字段的注解，作用于方法上，只对方法的第一个参数起效，且第一个参数必须是对象类型。
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Target(ElementType.METHOD)
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface Autofill {
    AutofillTypeEnum type() default AutofillTypeEnum.INSERT;
}
