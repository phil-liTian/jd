package com.example.demo.mq;

import com.example.demo.config.RabbitMQConfig;
import com.example.demo.entity.Order;
import com.example.demo.entity.OrderMessage;
import com.example.demo.mapper.OrderMapper;
import com.rabbitmq.client.Channel;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.util.Deque;
import java.util.concurrent.ConcurrentLinkedDeque;

@Component
public class OrderMessageConsumer {

    private static final Logger log = LoggerFactory.getLogger(OrderMessageConsumer.class);

    @Autowired
    private OrderMapper orderMapper;

    private final Deque<String> directLog = new ConcurrentLinkedDeque<>();
    private final Deque<String> topicLog = new ConcurrentLinkedDeque<>();
    private final Deque<String> deadLog = new ConcurrentLinkedDeque<>();

    @RabbitListener(queues = RabbitMQConfig.ORDER_QUEUE)
    public void handleDirect(OrderMessage message, Channel channel, Message raw) throws IOException {
        try {
            Order order = new Order();
            order.setOrderId(message.getOrderId());
            order.setAmount(message.getAmount());
            order.setStatus("CREATED");
            order.setSource("order.queue");
            orderMapper.insert(order);

            log.info("[Direct 消费者] 订单落库成功, orderId={}, dbId={}", message.getOrderId(), order.getId());
            directLog.offerFirst("[Direct] 落库成功 orderId=" + message.getOrderId() + " dbId=" + order.getId());
            channel.basicAck(raw.getMessageProperties().getDeliveryTag(), false);
        } catch (Exception e) {
            log.error("[Direct 消费者] 落库失败, orderId={}, error={}", message.getOrderId(), e.getMessage());
            directLog.offerFirst("[Direct] 落库失败 orderId=" + message.getOrderId());
            channel.basicNack(raw.getMessageProperties().getDeliveryTag(), false, false);
        }
    }

    @RabbitListener(queues = RabbitMQConfig.PAY_QUEUE)
    public void handlePayTopic(OrderMessage message, Channel channel, Message raw) throws IOException {
        long tag = raw.getMessageProperties().getDeliveryTag();
        if (Math.random() < 0.5) {
            log.warn("[Topic-Pay 消费者] 模拟处理失败，nack: {}", message);
            topicLog.offerFirst("[Topic-Pay 失败 nack] " + message);
            channel.basicNack(tag, false, false);
        } else {
            log.info("[Topic-Pay 消费者] 处理成功: {}", message);
            topicLog.offerFirst("[Topic-Pay 成功] " + message);
            channel.basicAck(tag, false);
        }
    }

    @RabbitListener(queues = RabbitMQConfig.CANCEL_QUEUE)
    public void handleCancelTopic(OrderMessage message, Channel channel, Message raw) throws IOException {
        log.info("[Topic-Cancel 消费者] 收到消息: {}", message);
        topicLog.offerFirst("[Topic-Cancel] " + message);
        channel.basicAck(raw.getMessageProperties().getDeliveryTag(), false);
    }

    @RabbitListener(queues = RabbitMQConfig.DEAD_QUEUE)
    public void handleDeadLetter(OrderMessage message, Channel channel, Message raw) throws IOException {
        log.info("[死信队列消费者] 收到死信消息: {}", message);
        deadLog.offerFirst("[DLX] " + message);
        channel.basicAck(raw.getMessageProperties().getDeliveryTag(), false);
    }

    public Deque<String> getDirectLog() { return directLog; }
    public Deque<String> getTopicLog() { return topicLog; }
    public Deque<String> getDeadLog() { return deadLog; }
}

