package com.jd.paas.custom.mp.contract.annotation;





import com.jd.paas.custom.mp.contract.desensitizeds.PermissionType;

import java.lang.annotation.*;

@Target({ElementType.FIELD,ElementType.METHOD})
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface Desensitized {

    String regex() default "";

    String replacement() default "";

    PermissionType type() default PermissionType.None;

    /**
     * 0:无
     * 1:列表
     * 2：导出
     * 3：列表、导出
     * @return
     */
    int sourceType() default 0;
}

