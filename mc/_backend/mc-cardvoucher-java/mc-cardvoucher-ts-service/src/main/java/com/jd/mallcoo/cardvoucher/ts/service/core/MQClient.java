package com.jd.mallcoo.cardvoucher.ts.service.core;

import lombok.extern.slf4j.Slf4j;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * 消息队列客户端
 * 对应 C#: Mc.CardVoucher.TaskService.Core.MQClient
 */
@Slf4j
@Component
public class MQClient {

    /**
     * RabbitMQ默认的客户端名
     */
    public static final String NAME = "Coupon";

    @Value("${spring.rabbitmq.uri:}")
    private String connectionString;

    @Autowired
    private RabbitTemplate rabbitTemplate;

    private static MQClient instance;

    /**
     * 获取MQClient单例实例
     *
     * @return MQClient实例
     */
    public static synchronized MQClient getClient() {
        if (instance == null) {
            instance = new MQClient();
        }
        return instance;
    }

    /**
     * 获取RabbitMQ客户端（带连接字符串和名称）
     *
     * @param connectionString 连接地址
     * @param name             客户端名称
     * @return MQClient实例
     */
    public static MQClient getClient(String connectionString, String name) {
        MQClient client = getClient();
        if (connectionString != null && !connectionString.isEmpty()) {
            client.connectionString = connectionString;
        }
        return client;
    }

    /**
     * 获取RabbitMQ客户端（带名称）
     *
     * @param name 客户端名称
     * @return MQClient实例
     */
    public static MQClient getClient(String name) {
        return getClient("", name);
    }

    /**
     * 发布消息
     *
     * @param message    消息内容
     * @param routingKey 路由键
     * @param exchange   交换机名称
     * @param <T>        消息类型
     */
    public <T> void publish(T message, String routingKey, String exchange) {
        try {
            rabbitTemplate.convertAndSend(exchange, routingKey, message);
            log.debug("Message published to exchange: {}, routingKey: {}", exchange, routingKey);
        } catch (Exception e) {
            log.error("Failed to publish message to exchange: {}, routingKey: {}", exchange, routingKey, e);
            throw new RuntimeException("Failed to publish message", e);
        }
    }

    /**
     * 内部日志类
     * 对应 C#: Mc.CardVoucher.TaskService.Core.Log
     */
    @Slf4j
    public static class Log {

        /**
         * 记录调试日志
         *
         * @param info     日志信息
         * @param dataObj  数据对象
         */
        public void logDebug(String info, Object dataObj) {
            log.debug("{} - {}", info, dataObj);
        }

        /**
         * 记录错误日志
         *
         * @param errorMessage 错误消息
         * @param ex           异常
         * @param dataObj      数据对象
         */
        public void logError(String errorMessage, Exception ex, Object dataObj) {
            log.error("{} - {}【{}】", errorMessage, dataObj, ex.toString());
        }
    }
}
