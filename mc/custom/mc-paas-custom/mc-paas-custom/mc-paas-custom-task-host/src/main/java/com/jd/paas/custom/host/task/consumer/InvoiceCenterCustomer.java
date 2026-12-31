package com.jd.paas.custom.host.task.consumer;

import org.springframework.stereotype.Component;

import com.jd.paas.custom.common.utils.McHttpUtil;
import com.rabbitmq.client.Channel;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Value;

import java.io.IOException;
import java.nio.charset.StandardCharsets;

/**
 * @Author penghaiqing3
 * @Date 2025/4/3 16:26
 * @Desc TODO
 */
@Component
public class InvoiceCenterCustomer {
    private static final Logger logger = LoggerFactory.getLogger(InvoiceCenterCustomer.class);


    @Value("${invoicecenter.service.url}")
    private String invoiceCenterServiceUrl;

    /**
     * 处理邀新消息
     * @param message 消息内容
     */
    @RabbitListener(queues = "${rabbitmq.invoicecenter.mail.send.notify.queue}", concurrency = "2-5")
    public void processEmailMessage(Message message, Channel channel) {
        try {
            // 获取消息内容
            String content = new String(message.getBody(), StandardCharsets.UTF_8);
            String ret = new McHttpUtil().post(invoiceCenterServiceUrl+"Transfer/UpdateEmailStatus",content);
        } catch (Exception e) {
            logger.error("处理邮件消息失败", e);
        }
        finally {
            try {
                channel.basicAck(message.getMessageProperties().getDeliveryTag(), false);
            } catch (IOException e) {
                logger.error("ack-email", e);
            }
        }
    }
}
