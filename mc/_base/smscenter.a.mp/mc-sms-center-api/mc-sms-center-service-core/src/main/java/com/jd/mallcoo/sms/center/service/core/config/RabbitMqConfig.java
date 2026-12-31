package com.jd.mallcoo.sms.center.service.core.config;

import org.springframework.amqp.core.DirectExchange;
import org.springframework.amqp.core.Exchange;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * @author liuxiaoqing45
 * @date 2024-07-29
 */
@Configuration
public class RabbitMqConfig {
    @Bean
    public Exchange directExchange() {
        return new DirectExchange("SmsCenter",true,false); // 替换为你的exchange名称
    }
}
