package com.jd.mallcoo.common.core.message.runner.mq;

import org.springframework.amqp.core.DirectExchange;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * Rabbitmq 配置
 *
 * @author yuanchengman
 * @date 2021-08-26
 */
@Configuration
public class RabbitMqConfig {
    @Bean
    public DirectExchange eventExchange() {
        return new DirectExchange(RabbitMqUtil.EVENT_EXCHANGE_NAME);
    }

    @Bean
    public DirectExchange bizExchange() {
        return new DirectExchange(RabbitMqUtil.BIZ_EXCHANGE_NAME);
    }
}
