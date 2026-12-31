package com.jd.mallcoo.task.core.rabbitmq;

import org.springframework.amqp.core.Binding;
import org.springframework.amqp.core.BindingBuilder;
import org.springframework.amqp.core.DirectExchange;
import org.springframework.amqp.core.Queue;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * RabbitMq配置
 *
 * @author yuanchengman
 * @date 2022-06-02
 */
@Configuration
public class RabbitMqConfig {
    @Value("${rabbitmq.rabbitMqUseStateRouteKey}")
    private String routingKey;
    @Value("${rabbitmq.rabbitMqUploadCardVoucherUseStateQueue}")
    private String queueName;
    @Value("${rabbitmq.rabbitMqUseStateExchange}")
    private String exchangeName;

    @Bean("useStateQueue")
    public Queue useStateQueue() {
        return new Queue(queueName);
    }

    @Bean(name = "useStateExchange")
    public DirectExchange useStateExchange() {
        return new DirectExchange(exchangeName, true, false);
    }

    @Bean
    public Binding moduleBinding(@Qualifier("useStateQueue") Queue queue,
                                 @Qualifier("useStateExchange") DirectExchange customExchange) {
        return BindingBuilder.bind(queue).to(customExchange).with(routingKey);
    }
}
