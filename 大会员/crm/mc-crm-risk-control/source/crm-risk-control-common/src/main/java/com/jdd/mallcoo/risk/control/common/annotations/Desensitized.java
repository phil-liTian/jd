package com.jdd.mallcoo.risk.control.common.annotations;



import com.jdd.mallcoo.crm.risk.control.enums.SensitiveTypeEnum;

import java.lang.annotation.*;

/**
 * 数据脱敏注解
 *
 * @author yuanchengman
 * @date 2021-01-25
 */
@Target({ElementType.FIELD, ElementType.METHOD})
@Retention(RetentionPolicy.RUNTIME)
@Inherited
@Documented
//若用fastjson，则不需要下面两个注解
//@JacksonAnnotationsInside
//@JsonSerialize(using = DesensitizedSerializer.class)
public @interface Desensitized {
    /**
     * 脱敏字段类型
     *
     * @return
     */
    SensitiveTypeEnum value() default SensitiveTypeEnum.NONE;
}
