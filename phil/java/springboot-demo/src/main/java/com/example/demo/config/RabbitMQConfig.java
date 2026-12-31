package com.example.demo.config;

import org.springframework.amqp.core.*;
import org.springframework.amqp.support.converter.DefaultJackson2JavaTypeMapper;
import org.springframework.amqp.support.converter.Jackson2JsonMessageConverter;
import org.springframework.amqp.support.converter.MessageConverter;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.HashMap;
import java.util.Map;

@Configuration
public class RabbitMQConfig {

    @Bean
    public MessageConverter jsonMessageConverter() {
        Jackson2JsonMessageConverter converter = new Jackson2JsonMessageConverter();
        DefaultJackson2JavaTypeMapper typeMapper = new DefaultJackson2JavaTypeMapper();
        typeMapper.setTrustedPackages("com.example.demo.entity");
        converter.setJavaTypeMapper(typeMapper);
        return converter;
    }

    // ===== Direct 交换机 =====
    public static final String DIRECT_EXCHANGE = "order.direct";
    public static final String ORDER_QUEUE = "order.queue";
    public static final String ROUTING_KEY_CREATED = "order.created";

    @Bean
    public DirectExchange directExchange() {
        return new DirectExchange(DIRECT_EXCHANGE);
    }

    @Bean
    public Queue orderQueue() {
        return new Queue(ORDER_QUEUE, true);
    }

    @Bean
    public Binding orderQueueBinding() {
        return BindingBuilder.bind(orderQueue()).to(directExchange()).with(ROUTING_KEY_CREATED);
    }

    // ===== Topic 交换机 =====
    public static final String TOPIC_EXCHANGE = "order.topic";
    public static final String PAY_QUEUE = "order.pay.queue";
    public static final String CANCEL_QUEUE = "order.cancel.queue";

    @Bean
    public TopicExchange topicExchange() {
        return new TopicExchange(TOPIC_EXCHANGE);
    }

    @Bean
    public Queue payQueue() {
        return new Queue(PAY_QUEUE, true);
    }

    @Bean
    public Queue cancelQueue() {
        return new Queue(CANCEL_QUEUE, true);
    }

    @Bean
    public Binding payQueueBinding() {
        return BindingBuilder.bind(payQueue()).to(topicExchange()).with("order.pay.*");
    }

    @Bean
    public Binding cancelQueueBinding() {
        return BindingBuilder.bind(cancelQueue()).to(topicExchange()).with("order.#");
    }

    // ===== 死信队列（DLX）=====
    public static final String DLX_EXCHANGE = "order.dlx";
    public static final String TTL_QUEUE = "order.ttl.queue";
    public static final String DEAD_QUEUE = "order.dead.queue";

    @Bean
    public DirectExchange dlxExchange() {
        return new DirectExchange(DLX_EXCHANGE);
    }

    @Bean
    public Queue ttlQueue() {
        Map<String, Object> args = new HashMap<>();
        args.put("x-dead-letter-exchange", DLX_EXCHANGE);
        args.put("x-dead-letter-routing-key", "order.dead");
        args.put("x-message-ttl", 5000);
        return new Queue(TTL_QUEUE, true, false, false, args);
    }

    @Bean
    public Queue deadQueue() {
        return new Queue(DEAD_QUEUE, true);
    }

    @Bean
    public Binding deadQueueBinding() {
        return BindingBuilder.bind(deadQueue()).to(dlxExchange()).with("order.dead");
    }
}
