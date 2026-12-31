package com.jd.mallcoo.invitelease.service.core.consumer;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.invitelease.service.core.service.InviteService;
import com.rabbitmq.client.Channel;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.nio.charset.StandardCharsets;

@Component
public class InviteConsumer {

    private static final Logger logger = LoggerFactory.getLogger(InviteConsumer.class);

    @Autowired
    private InviteService inviteService;


    /**
     * 处理开卡消息
     * @param message 消息内容
     */
    @RabbitListener(queues = "${rabbitmq.invite.opencard.queue}", concurrency = "2-5")
    public void processStudentMessage(Message message, Channel channel) {
        try {
            // 获取消息内容
            String content = new String(message.getBody(), StandardCharsets.UTF_8);
            logger.info("收到注册消息: {}", content);
            inviteService.MQOpenOrBindingMallCard(content);
        } catch (Exception e) {
            logger.error("处理开卡消息失败", e);
        }
        finally {
            try {
                channel.basicAck(message.getMessageProperties().getDeliveryTag(), false);
            } catch (IOException e) {
                logger.error("ack-student", e);
            }
        }
    }


}
