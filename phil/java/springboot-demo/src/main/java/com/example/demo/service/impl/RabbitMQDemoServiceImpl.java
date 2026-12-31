package com.example.demo.service.impl;

import com.example.demo.config.RabbitMQConfig;
import com.example.demo.entity.OrderMessage;
import com.example.demo.service.RabbitMQDemoService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class RabbitMQDemoServiceImpl implements RabbitMQDemoService {

    private static final Logger log = LoggerFactory.getLogger(RabbitMQDemoServiceImpl.class);

    @Autowired
    private RabbitTemplate rabbitTemplate;

    @Override
    public void sendDirect(OrderMessage message) {
        rabbitTemplate.convertAndSend(RabbitMQConfig.DIRECT_EXCHANGE, RabbitMQConfig.ROUTING_KEY_CREATED, message);
        log.info("[Direct] 发送消息: {}", message);
    }

    @Override
    public void sendTopic(OrderMessage message, String routingKey) {
        rabbitTemplate.convertAndSend(RabbitMQConfig.TOPIC_EXCHANGE, routingKey, message);
        log.info("[Topic] 发送消息, routingKey={}, message={}", routingKey, message);
    }

    @Override
    public void sendToDlx(OrderMessage message) {
        rabbitTemplate.convertAndSend(RabbitMQConfig.TTL_QUEUE, message);
        log.info("[DLX] 发送 TTL 消息（5s 后进死信队列）: {}", message);
    }
}
