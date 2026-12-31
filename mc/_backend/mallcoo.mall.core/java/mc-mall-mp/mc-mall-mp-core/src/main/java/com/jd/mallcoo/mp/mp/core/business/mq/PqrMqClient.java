package com.jd.mallcoo.mp.mp.core.business.mq;

import lombok.extern.slf4j.Slf4j;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * 带参二维码消息队列客户端
 * 对应C#的 Mc.Mall.MP.Business.Core.PQRMQClient
 */
@Slf4j
@Component
public class PqrMqClient {

    /**
     * RabbitMQ默认的客户端名
     */
    public static final String NAME = "PQR";

    private static final String QUEUE_NAME = "PQR.Scan.Record";
    private static final String ROUTE_KEY = "PQR.Scan.RouteKey";
    private static final String EXCHANGE = "PQR.Scan.Notify";

    private final RabbitTemplate rabbitTemplate;

    @Autowired
    public PqrMqClient(RabbitTemplate rabbitTemplate) {
        this.rabbitTemplate = rabbitTemplate;
    }

    /**
     * 发布带参二维码事件
     *
     * @param message 消息对象
     * @param <T>   消息类型
     * @return 是否发布成功
     */
    public <T> boolean publish(T message) {
        try {
            rabbitTemplate.convertAndSend(EXCHANGE, ROUTE_KEY, message);
            log.debug("PQR消息发布成功: {}", message);
            return true;
        } catch (Exception e) {
            log.error("PQR消息发布失败", e);
            return false;
        }
    }

    /**
     * 发布带参二维码事件（指定交换机和路由键）
     *
     * @param message  消息对象
     * @param exchange 交换机
     * @param routeKey 路由键
     * @param <T>    消息类型
     * @return 是否发布成功
     */
    public <T> boolean publish(T message, String exchange, String routeKey) {
        try {
            rabbitTemplate.convertAndSend(exchange, routeKey, message);
            log.debug("PQR消息发布成功: exchange={}, routeKey={}", exchange, routeKey);
            return true;
        } catch (Exception e) {
            log.error("PQR消息发布失败", e);
            return false;
        }
    }
}
