package com.jd.paas.custom.host.task.consumer;

import com.jd.paas.custom.common.utils.McHttpUtil;
import com.rabbitmq.client.Channel;
import lombok.extern.slf4j.Slf4j;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.nio.charset.StandardCharsets;

/**
 * @Author penghaiqing3
 * @Date 2025/3/5 17:49
 * @Desc 用户开绑卡时间
 */
@Component
public class InviteCustomer {

    private static final Logger logger = LoggerFactory.getLogger(InviteCustomer.class);


    @Value("${invite.service.url}")
    private String inviteServiceUrl;

    /**
     * 处理邀新消息
     * @param message 消息内容
     */
    @RabbitListener(queues = "${rabbitmq.invite.queue}", concurrency = "2-5")
    public void processInviteMessage(Message message, Channel channel) {
        try {
            // 获取消息内容
            String content = new String(message.getBody(), StandardCharsets.UTF_8);
            logger.info("收到学生认证消息: {}", content);
            String ret = new McHttpUtil().post(inviteServiceUrl+"Invite/StudentInviteSuccess",content);
        } catch (Exception e) {
            logger.error("处理学生认证消息失败", e);
        }
        finally {
            try {
                channel.basicAck(message.getMessageProperties().getDeliveryTag(), false);
            } catch (IOException e) {
                logger.error("ack-invite", e);
            }
        }
    }
}


