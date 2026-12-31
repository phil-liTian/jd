package com.example.demo.service;

import com.example.demo.entity.OrderMessage;

public interface RabbitMQDemoService {
    void sendDirect(OrderMessage message);
    void sendTopic(OrderMessage message, String routingKey);
    void sendToDlx(OrderMessage message);
}
