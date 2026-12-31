package com.jd.mallcoo.crm.config;

import org.springframework.boot.autoconfigure.condition.ConditionalOnExpression;
import org.springframework.context.annotation.Configuration;

/**
 * 私有化crm Bean
 *
 * @author yuanchengman
 * @date 2021-07-29
 */
@Configuration
@ConditionalOnExpression("!${cloud.deploy:false}")
public class LocalBeanConfig {
}
