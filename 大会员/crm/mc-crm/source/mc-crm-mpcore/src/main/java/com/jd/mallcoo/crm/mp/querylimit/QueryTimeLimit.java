package com.jd.mallcoo.crm.mp.querylimit;

import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;

/**
 * <p>限制查询的时间范围注解。</p>
 * <p>使用该注解的方法，若参数中的参数名有与 fieldNames 匹配，则更新成用户配置中的值。</p>
 *
 * @author yuanchengman
 * @date 2021-01-27
 */
@Target(ElementType.METHOD)
@Retention(RetentionPolicy.RUNTIME)
public @interface QueryTimeLimit {
    /**
     * 时间范围限制各类，是查询还是导出。
     *
     * @return
     */
    QueryTimeLimitCategoryEnum category() default QueryTimeLimitCategoryEnum.QUERY;

    /**
     * 数据查询限制的业务类型
     *
     * @return
     */
    QueryTimeLimitTypeEnum type();

    /**
     * 要修改的字段名。
     *
     * @return string [ ]
     */
    String[] fieldNames();
}
