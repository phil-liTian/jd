package com.jd.mallcoo.custom.core.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.AmqpTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * @author liuxiaoqing45
 * @date 2024-06-06
 */
@Component
public class MqSendService {

    @Autowired
    private AmqpTemplate rabbitTemplate;

    private Logger logger = LoggerFactory.getLogger(getClass());

    public <T> boolean sendMessage(String exchange, String routingKey, T message) {
        try{
            this.rabbitTemplate.convertAndSend(exchange,routingKey, JsonUtil.serialize(message));
            return true;
        }catch (Exception e){
            logger.warn("消息发送失败exchange:{}, routingKey:{},message:{}",exchange,routingKey,JsonUtil.serialize(message),e);
            return  false;
        }
    }
}