package com.jd.paas.custom.host.task.consumer;

import com.jd.paas.custom.common.utils.McHttpUtil;
import com.rabbitmq.client.Channel;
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
 * @Date 2025/4/3 16:26
 * @Desc 微信插卡同步发票中心
 */
@Component
public class InoviceWxUserAuthCustomer {
    private static final Logger logger = LoggerFactory.getLogger(InoviceWxUserAuthCustomer.class);


    @Value("${invoicecenter.service.url}")
    private String invoiceCenterServiceUrl;

    /**
     * 处理邀新消息
     * @param message 消息内容
     */
    @RabbitListener(queues = "${rabbitmq.invoicecenter.weixin.user.auth.queue}", concurrency = "2-5")
    public void processWxMessage(Message message, Channel channel) {
        try {
            // 获取消息内容
            String content = new String(message.getBody(), StandardCharsets.UTF_8);
            String ret = new McHttpUtil().post(invoiceCenterServiceUrl+"Transfer/WxAuth",content);
        } catch (Exception e) {
            logger.error("处理授权消息失败", e);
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
