package com.jd.mallcoo.crm.mp.config;

import com.jd.mallcoo.crm.mp.service.common.ApiService;
import com.jd.mallcoo.crm.mp.service.common.impl.LocalApiService;
import org.springframework.boot.autoconfigure.condition.ConditionalOnExpression;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * Local crm Bean
 *
 * @author yuanchengman
 * @date 2021-08-03
 */
@Configuration
@ConditionalOnExpression("!${cloud.deploy:false}")
public class LocalBeanConfig {
    @Bean
    public ApiService apiService(){
        return new LocalApiService();
    }
}
