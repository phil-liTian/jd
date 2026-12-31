package com.jd.paas.custom.host.task.consumer;

import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.task.core.service.CYDYCService;
import com.rabbitmq.client.Channel;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.core.MessageProperties;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.amqp.support.AmqpHeaders;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.messaging.handler.annotation.Header;
import org.springframework.stereotype.Component;

import java.io.IOException;


@Component
public class ActivitySignNotifyCustomer {

    @Autowired
    private CYDYCService cydycService;

    /**
     * 大悦城摩天轮报名成功
     * @param message 消息内容
     * @param channel 消息通道
     * @param properties
     * @param deliveryTag 消息标签
     * @throws IOException io异常
     */
    @RabbitListener(queues = "${rabbitmq.activity.sign.queue}", concurrency = "2-5")
    public void processInviteMessage(String message, Channel channel,
                                     MessageProperties properties,
                                     @Header(AmqpHeaders.DELIVERY_TAG) long deliveryTag){
        try {
            // 调用ActivitySignService处理消息
            cydycService.activitySignNotify(message);
            channel.basicAck(deliveryTag, false);
        } catch (IOException e) {
            throw new RuntimeException(e);
        }
    }
}


