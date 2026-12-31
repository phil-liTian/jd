package com.jd.mallcoo.invitelease.host.service.config;

import org.springframework.amqp.core.*;
import org.springframework.amqp.rabbit.connection.ConnectionFactory;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.amqp.support.converter.Jackson2JsonMessageConverter;
import org.springframework.amqp.support.converter.MessageConverter;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;


/**
 * @Author penghaiqing3
 * @Date 2025/3/5 17:49
 * @Desc rabbitmq配置
 */
@Configuration
public class RabbitMqConfig {

    // 用户交换机名称
    @Value("${rabbitmq.user.exchange}")
    private String userExchange;

    // 用户消息路由键
    @Value("${rabbitmq.user.routing.key}")
    private String userRoutingKey;

    //开绑卡消息
    @Value("${rabbitmq.invite.opencard.queue}")
    private String inviteOpenCardQueue;

    /**
     * 声明用户交换机
     */
    @Bean
    public DirectExchange userExchange() {
        return new DirectExchange(userExchange, true, false);
    }


    @Bean
    public Queue inviteOpenCardQueue() {
        return QueueBuilder.durable(inviteOpenCardQueue)
                .build();
    }

    @Bean
    public Binding bindingInviteOpenCardQueue() {
        return BindingBuilder.bind(inviteOpenCardQueue())
                .to(userExchange())
                .with(userRoutingKey);
    }

    /**
     * 配置消息转换器
     */
    @Bean
    public MessageConverter jsonMessageConverter() {
        return new Jackson2JsonMessageConverter();
    }

    /**
     * 配置RabbitTemplate
     */
    @Bean
    public RabbitTemplate rabbitTemplate(ConnectionFactory connectionFactory) {
        RabbitTemplate rabbitTemplate = new RabbitTemplate(connectionFactory);
        rabbitTemplate.setMessageConverter(jsonMessageConverter());
        return rabbitTemplate;
    }

}
