package com.jd.mallcoo.common.core.message.runner.mq;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.ReturnedMessage;
import org.springframework.amqp.rabbit.connection.CorrelationData;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import javax.annotation.PostConstruct;
import java.text.MessageFormat;

/**
 * @author yuanchengman
 * @date 2021-07-28
 */
@Component
public class RabbitTemplateConfig implements RabbitTemplate.ConfirmCallback, RabbitTemplate.ReturnsCallback {

    private static final Logger LOGGER = LoggerFactory.getLogger(RabbitTemplateConfig.class);

    @Autowired
    private RabbitTemplate rabbitTemplate;

    @PostConstruct
    public void init() {
        rabbitTemplate.setConfirmCallback(this);
        rabbitTemplate.setReturnsCallback(this);
    }

    @Override
    public void confirm(CorrelationData correlationData, boolean ack, String cause) {
        LOGGER.info(MessageFormat.format("ConfirmCallback -> 唯一标识：{0}，确认结果：{1}，失败原因：{2}", correlationData, ack, cause));
    }

    @Override
    public void returnedMessage(ReturnedMessage returnedMessage) {
        LOGGER.error(MessageFormat.format("ReturnsCallback -> {0}", returnedMessage));
    }
}
