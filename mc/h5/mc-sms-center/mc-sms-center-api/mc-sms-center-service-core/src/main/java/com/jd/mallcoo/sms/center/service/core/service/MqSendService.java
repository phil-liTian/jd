package com.jd.mallcoo.sms.center.service.core.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.AmqpTemplate;
import org.springframework.amqp.core.Exchange;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * @author liuxiaoqing45
 * @date 2024-07-29
 */
@Component
public class MqSendService {

    @Autowired
    private AmqpTemplate rabbitTemplate;

    @Autowired
    private Exchange directExchange; // 注入上面定义的exchange

    private Logger logger = LoggerFactory.getLogger(getClass());

    public <T> boolean sendMessage(String routingKey, T message) {
        this.rabbitTemplate.convertAndSend(directExchange.getName(),routingKey, JsonUtil.serialize(message));
        return true;
    }
}
