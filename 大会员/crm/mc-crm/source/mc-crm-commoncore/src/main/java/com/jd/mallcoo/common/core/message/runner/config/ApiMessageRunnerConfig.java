package com.jd.mallcoo.common.core.message.runner.config;

import com.jd.mallcoo.common.core.message.runner.*;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Conditional;
import org.springframework.context.annotation.Configuration;

/**
 * 自定义bean加载
 *
 * @author yuanchengman
 * @date 2021-08-05
 */
@Configuration
public class ApiMessageRunnerConfig {
    @Bean(name = "abstractApiMessageRunner")
    @Conditional(LocalCondition.class)
    public AbstractApiMessageRunner localApiMessageRunner() {
        return new LocalApiMessageRunner();
    }

    @Bean(name = "abstractApiMessageRunner")
    @Conditional(SaasCondition.class)
    public AbstractApiMessageRunner saasApiMessageRunner() {
        return new SaasApiMessageRunner();
    }
}
