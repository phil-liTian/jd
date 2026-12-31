package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.entity.Order;
import com.example.demo.entity.OrderMessage;
import com.example.demo.mapper.OrderMapper;
import com.example.demo.mq.OrderMessageConsumer;
import com.example.demo.service.RabbitMQDemoService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.amqp.rabbit.listener.RabbitListenerEndpointRegistry;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.math.BigDecimal;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.UUID;

@Tag(name = "RabbitMQ 消息队列演示")
@RestController
@RequestMapping("/api/rabbitmq")
public class RabbitMQDemoController {

    @Autowired
    private RabbitMQDemoService rabbitMQDemoService;

    @Autowired
    private OrderMessageConsumer orderMessageConsumer;

    @Autowired
    private OrderMapper orderMapper;

    @Autowired
    private RabbitListenerEndpointRegistry listenerRegistry;

    /**
     * 停止所有消费者（消息会积压在队列，可在管理界面查看）
     */
    @Operation(summary = "停止所有消费者")
    @PostMapping("/consumer/stop")
    public Result<String> stopConsumers() {
        listenerRegistry.stop();
        return Result.success("消费者已停止，消息将积压在队列中");
    }

    /**
     * 启动所有消费者
     */
    @Operation(summary = "启动所有消费者")
    @PostMapping("/consumer/start")
    public Result<String> startConsumers() {
        listenerRegistry.start();
        return Result.success("消费者已启动");
    }

    /**
     * 查看消费者运行状态
     */
    @Operation(summary = "查看消费者状态")
    @GetMapping("/consumer/status")
    public Result<Boolean> consumerStatus() {
        return Result.success(listenerRegistry.isRunning());
    }

    /**
     * 直连交换机：发送到 order.queue（routing key = order.created），消费者落库到 order 表
     * 示例：POST /api/rabbitmq/send/direct  body: {"orderId":"O001","amount":99.9}
     */
    @Operation(summary = "发送 Direct 消息", description = "发送到直连交换机 order.direct，消费者收到后写入数据库 order 表")
    @PostMapping("/send/direct")
    public Result<String> sendDirect(@RequestBody OrderMessage message) {
        if (message.getOrderId() == null) {
            message.setOrderId(UUID.randomUUID().toString().substring(0, 8));
        }
        if (message.getAmount() == null) {
            message.setAmount(BigDecimal.valueOf(100));
        }
        rabbitMQDemoService.sendDirect(message);
        return Result.success("Direct 消息已发送，orderId=" + message.getOrderId());
    }

    /**
     * 主题交换机：按 routingKey 路由，order.pay.* 命中 pay 队列，order.# 命中 cancel 队列
     * 示例：POST /api/rabbitmq/send/topic  body: {"orderId":"O002","amount":50,"routingKey":"order.pay.alipay"}
     */
    @Operation(summary = "发送 Topic 消息", description = "routingKey 示例: order.pay.alipay / order.cancel / order.pay.wechat")
    @PostMapping("/send/topic")
    public Result<String> sendTopic(@RequestBody OrderMessage message) {
        if (message.getOrderId() == null) {
            message.setOrderId(UUID.randomUUID().toString().substring(0, 8));
        }
        String routingKey = message.getRoutingKey() != null ? message.getRoutingKey() : "order.pay.default";
        rabbitMQDemoService.sendTopic(message, routingKey);
        return Result.success("Topic 消息已发送，routingKey=" + routingKey);
    }

    /**
     * 死信队列：消息进入 TTL 队列（5s 后自动转入死信队列 order.dead.queue）
     * 示例：POST /api/rabbitmq/send/dlx  body: {"orderId":"O003","amount":200}
     */
    @Operation(summary = "发送延迟消息（死信队列）", description = "消息 5 秒后自动转入死信队列，可用于延迟任务/重试")
    @PostMapping("/send/dlx")
    public Result<String> sendDlx(@RequestBody OrderMessage message) {
        if (message.getOrderId() == null) {
            message.setOrderId(UUID.randomUUID().toString().substring(0, 8));
        }
        rabbitMQDemoService.sendToDlx(message);
        return Result.success("TTL 消息已发送，5s 后进入死信队列，orderId=" + message.getOrderId());
    }

    /**
     * 查看消费历史：内存日志 + 数据库最近 20 条订单
     * 示例：GET /api/rabbitmq/status
     */
    @Operation(summary = "查看消费历史", description = "返回内存消费日志 + 数据库 order 表最近 20 条记录")
    @GetMapping("/status")
    public Result<Map<String, Object>> status() {
        Map<String, Object> result = new LinkedHashMap<>();
        Map<String, List<String>> logs = new LinkedHashMap<>();
        logs.put("direct", List.copyOf(orderMessageConsumer.getDirectLog()));
        logs.put("topic", List.copyOf(orderMessageConsumer.getTopicLog()));
        logs.put("dead", List.copyOf(orderMessageConsumer.getDeadLog()));
        result.put("consumerLogs", logs);
        result.put("dbOrders", orderMapper.findRecent(20));
        return Result.success(result);
    }
}
