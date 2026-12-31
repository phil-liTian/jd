package com.jd.mallcoo.common.core.message.runner.config;

import cn.hutool.core.util.StrUtil;
import org.springframework.context.annotation.Condition;
import org.springframework.context.annotation.ConditionContext;
import org.springframework.core.type.AnnotatedTypeMetadata;

/**
 * @author yuanchengman
 * @date 2021-08-05
 */
public class LocalCondition implements Condition {
    @Override
    public boolean matches(ConditionContext conditionContext, AnnotatedTypeMetadata annotatedTypeMetadata) {
        String type = conditionContext.getEnvironment().getProperty("cloud.deploy");
        return StrUtil.isEmpty(type) || "false".equalsIgnoreCase(type);
    }
}
