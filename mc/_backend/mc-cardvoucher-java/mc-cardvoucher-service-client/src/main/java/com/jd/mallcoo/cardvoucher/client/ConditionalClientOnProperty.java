package com.jd.mallcoo.cardvoucher.client;

import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;
import org.springframework.context.annotation.Condition;
import org.springframework.context.annotation.Conditional;
import org.springframework.core.env.Environment;
import org.springframework.beans.factory.NoSuchBeanDefinitionException;
import org.springframework.context.annotation.ConditionContext;
import org.springframework.core.type.AnnotatedTypeMetadata;
import org.springframework.util.StringUtils;

/**
 * 配置不存在则忽略Bean的初始化
 */
@Target({ElementType.TYPE, ElementType.METHOD})
@Retention(RetentionPolicy.RUNTIME)
@Conditional(ConditionalClientOnProperty.ConditionOnProperty.class)
public @interface ConditionalClientOnProperty {
    String name();

    class ConditionOnProperty implements Condition {
        @Override
        public boolean matches(ConditionContext context, AnnotatedTypeMetadata metadata) {
            try {
                Environment env = context.getBeanFactory().getBean(Environment.class);
                String propertyName = (String) metadata
                        .getAnnotationAttributes(ConditionalClientOnProperty.class.getName())
                        .get("name");
                String actualValue = env.getProperty(propertyName);
                return StringUtils.hasText(actualValue);
            } catch (Exception e) {
                return true;
            }
        }
    }
}