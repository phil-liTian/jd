package com.jd.mallcoo.tuan.common.mq;

import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import com.jd.mallcoo.tuan.common.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.AmqpTemplate;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.core.Queue;
import org.springframework.amqp.rabbit.core.RabbitAdmin;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.Objects;
import java.util.function.Function;

/**
 * @author zhuanzhiwu
 */
@Component
public class MqSendService {

    @Autowired
    private AmqpTemplate rabbitTemplate;
    @Autowired
    private RabbitAdmin rabbitAdmin;

    private final Logger logger = LoggerFactory.getLogger(getClass());

    public <T> boolean sendMessage(String exchange, String routingKey, T message) {
        try {
            this.rabbitTemplate.convertAndSend(exchange, routingKey, JsonUtil.obj2String(message)
                    , messagePostProcessor -> {
                        messagePostProcessor.getMessageProperties().setHeader("traceId", MyThreadLocalHelper.get("traceId"));
                        return messagePostProcessor;
                    });
            return true;
        } catch (Exception e) {
            logger.error("消息发送失败exchange:{}, routingKey:{},message:{}", exchange, routingKey, JsonUtil.obj2String(message), e);
            return false;
        }
    }

    /**
     * 直发队列，不走任何自定义交换机
     */
    public <T> boolean sendToQueue(String queueName, T message) {
        rabbitAdmin.declareQueue(new Queue(queueName, true));
        return sendMessage("", queueName, message);   // 空串即 default exchange
    }

    /**
     * 直发队列，不走任何自定义交换机
     */
    public <T> T getFromQueue(String queueName, Class<T> clazz) {
        if (rabbitAdmin.getQueueProperties(queueName) != null && !rabbitAdmin.getQueueProperties(queueName).isEmpty()) {
            Object received = rabbitTemplate.receiveAndConvert(queueName);
            if (received != null) {
                return JsonUtil.string2Obj(received.toString(), clazz);
            }
        }
        return null; // 或抛出业务异常
    }

}
