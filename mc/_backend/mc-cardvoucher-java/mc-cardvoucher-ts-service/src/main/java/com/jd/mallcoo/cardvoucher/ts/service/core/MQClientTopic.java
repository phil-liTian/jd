package com.jd.mallcoo.cardvoucher.ts.service.core;

import lombok.extern.slf4j.Slf4j;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * topic exchange模式的mq客户端
 */
@Slf4j
@Component
public class MQClientTopic {

    /**
     * RabbitMQ默认的客户端名 - 默认模式
     */
    public static final String NAME = "CouponTopic";

    @Autowired
    private RabbitTemplate rabbitTemplate;

    private static MQClientTopic instance;

    /**
     * 获取MQClientTopic单例实例
     *
     * @return MQClientTopic实例
     */
    public static synchronized MQClientTopic getClient() {
        if (instance == null) {
            instance = new MQClientTopic();
        }
        return instance;
    }

    /**
     * 发布消息（Topic模式）
     *
     * @param message      消息内容
     * @param routingKey   路由键
     * @param exchange     交换机名称
     * @param <T>          消息类型
     */
    public <T> void publish(T message, String routingKey, String exchange) {
        try {
            rabbitTemplate.convertAndSend(exchange, routingKey, message);
            log.debug("Message published to topic exchange: {}, routingKey: {}", exchange, routingKey);
        } catch (Exception e) {
            log.error("Failed to publish message to topic exchange: {}, routingKey: {}", exchange, routingKey, e);
            throw new RuntimeException("Failed to publish message", e);
        }
    }
}
